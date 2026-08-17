using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class DirectorFlagRepository:BaseRepository, IDirectorFlagRepository
    {
        List<KeyValuePair<string, Guid>> existingDirectorFlags = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedDirectorFlags;

        List<KeyValuePair<int?, Guid>> existingDirectors = new List<KeyValuePair<int?, Guid>>();
        ILookup<int?, Guid> groupedDirectors;

        enum flagtype
        {
            Restricted = 2,
            DHA = 3,
            DPSA = 1
        }

        public DirectorFlagRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Director Flag Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.directorflag.ToString();
                SetDateConfig();
                stats = new RepoStatistics(importType);

                existingDirectorFlags = GetExistingDirectorFlags();
                groupedDirectorFlags = existingDirectorFlags.ToLookup(c => c.Key, c => c.Value);

                existingDirectors = GetExistingDirectors();
                groupedDirectors = existingDirectors.ToLookup(c => c.Key, c => c.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private void SetDateConfig()
        {
            var dateConfig = GetImportDateConfiguration(service);
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_directorflagdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_directorflagstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_directorflagdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_directorflagenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<nvi_supplierdirectorflag> FilterByDates(List<nvi_supplierdirectorflag> crmDirectorFlags)
        {
            crmDirectorFlags = crmDirectorFlags
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmDirectorFlags.Count} using dates");

            return crmDirectorFlags;
        }

        public async Task ImportDirectorFlags()
        {
            try
            {
                Trace.WriteLine("Fetching Director Flags from CSD Database");
                var csdDirectorFlags = csdDatabase.uspGetSupplierDirectorFlags().ToList();
                stats.totalRecords = csdDirectorFlags.Count;
                Trace.WriteLine($"{stats.totalRecords} Director Flags retrieved");

                Trace.WriteLine($"Mapping to local SupplierDirectFlag objects");
                List<Objects.SupplierDirectFlag> supplierDirectFlags = MapStoredProcResultToDirectorFlags(csdDirectorFlags);

                int total = supplierDirectFlags.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_supplierdirectorflag> crmFlags = supplierDirectFlags.Select((f, index) => SetSupplierDirectorFlagInformation(f, index, total)).ToList();

                crmFlags = crmFlags.Where(f => f != null).ToList();
                
                stats.mappingSuccessCount = crmFlags.Count;

                crmFlags = FilterByDates(crmFlags);

                stats.excludedByDate = stats.mappingSuccessCount - crmFlags.Count;

                crmFlags.ForEach(flag =>
                {
                    var existingFlags = CheckIfDirectorFlagExistInCrm((string)flag["nvi_csdsupplierdirectorflagid"]);

                    if (existingFlags.Count > 0)
                    {
                        UpdateExisting(flag, existingFlags);
                    }
                    else
                    {
                        CreateNew(flag);
                    }
                });
                

                stats.totalInserts = createRequests.Count;
                stats.totalUpdates = updateRequests.Count;

                Trace.WriteLine($"{stats.totalUpdates} updates");
                Trace.WriteLine($"{stats.totalInserts} creations");
                
                Trace.WriteLine($"Running insert batches");
                var insertRunner = new InsertBatchRunner(service,_config,stats);
                await insertRunner.QueueBatches(createRequests);
                await insertRunner.ProcessBatches();
                
                Trace.WriteLine($"Running update batches");
                var updateRunner = new UpdateBatchRunner(service,_config,stats);
                await updateRunner.QueueBatches(updateRequests);
                await updateRunner.ProcessBatches();
                
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private List<SupplierDirectFlag> MapStoredProcResultToDirectorFlags(List<uspGetSupplierDirectorFlags_Result> csdDirectorFlags)
        {
            var flags = new List<SupplierDirectFlag>();

            foreach (var cSDSupplierDirectorFlag in csdDirectorFlags)
            {
                try
                {
                    SupplierDirectFlag supplierDirectFlag = new SupplierDirectFlag
                    {
                        DirectorsSupplierFlagDescription = cSDSupplierDirectorFlag.DirectorSupplierFlagDescription,
                        DirectorSupplierFlagLastVerificationDate = string.IsNullOrEmpty(cSDSupplierDirectorFlag.DirectorSupplierFlagLastVerificationDate) ? (DateTime?)null : DateTime.Parse(cSDSupplierDirectorFlag.DirectorSupplierFlagLastVerificationDate),
                        DirectorSupplierFlagType = cSDSupplierDirectorFlag.DirectorSupplierFlagType,
                        DirectorSupplierFlagValue = string.IsNullOrEmpty(cSDSupplierDirectorFlag.DirectorSupplierFlagValue) ? (bool?)null : (cSDSupplierDirectorFlag.DirectorSupplierFlagValue.Equals("1") || cSDSupplierDirectorFlag.DirectorSupplierFlagValue.Equals("true")),
                        DirectorId = cSDSupplierDirectorFlag.DirectorID,
                        Name = cSDSupplierDirectorFlag.DirectorSupplierFlagDescription,
                        DirectorFlagId = cSDSupplierDirectorFlag.DirectorSupplierFlagsID,
                        LastDateModified = cSDSupplierDirectorFlag.LastDateModified
                    };

                    flags.Add(supplierDirectFlag);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return flags;
        }

        private List<KeyValuePair<string, Guid>> GetExistingDirectorFlags()
        {
            Trace.WriteLine("Fetching existing Director Flags");

            var flagsFromDb = crmDatabase.nvsp_GetExistingSupplierDirectorFlags().ToList();

            

            return flagsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_CSDSupplierDirectorFlagID, e.nvi_supplierdirectorflagid)).ToList();
        }

        private List<KeyValuePair<int?, Guid>> GetExistingDirectors()
        {
            Trace.WriteLine("Fetching existing Directors");

            var directrorsFromDb = crmDatabase.nvsp_GetExistingSupplierDirectors().ToList();

            return directrorsFromDb.Select(e => new KeyValuePair<int?, Guid>(e.nvi_directorid, e.new_directorid)).ToList();

        }

        public nvi_supplierdirectorflag SetSupplierDirectorFlagInformation(SupplierDirectFlag CsdDirectorFlag, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }
            try
            {
                nvi_supplierdirectorflag supplierdirectorflag = new nvi_supplierdirectorflag();

                var directorReference = GetDirectorFromDirectorCode(CsdDirectorFlag.DirectorId);
                if (directorReference.Id != Guid.Empty)
                {
                    supplierdirectorflag.nvi_directorflagId = directorReference;
                }
                supplierdirectorflag.nvi_directorid = CsdDirectorFlag.DirectorId;
                //Option set
                supplierdirectorflag.nvi_directorsupplierflagtype = !string.IsNullOrEmpty(CsdDirectorFlag.DirectorSupplierFlagType) ? GetDirectorFlagType(CsdDirectorFlag.DirectorSupplierFlagType) : null;
                //Two option set
                supplierdirectorflag.nvi_directorsupplierflagvalue = CsdDirectorFlag.DirectorSupplierFlagValue;
                supplierdirectorflag.nvi_directorsupplierflagdescription = CsdDirectorFlag.DirectorsSupplierFlagDescription;
                supplierdirectorflag.nvi_directorsupplierflaglastverificationdate = CsdDirectorFlag.DirectorSupplierFlagLastVerificationDate;
                supplierdirectorflag["nvi_csdsupplierdirectorflagid"] = CsdDirectorFlag.DirectorFlagId.ToString();
                supplierdirectorflag.nvi_lastdatemodified = CsdDirectorFlag.LastDateModified;

                return supplierdirectorflag;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                return null;
            }
        }

        private EntityReference GetDirectorFromDirectorCode(string directorId)
        {
            if (string.IsNullOrEmpty(directorId))
            {
                return new EntityReference();
            }

            var directorIdInt = int.Parse(directorId);

            var matchingDirectors = groupedDirectors[directorIdInt];

            if (matchingDirectors.Count() == 0)
            {
                return new EntityReference();
            }

            var existingDirectorsById = matchingDirectors.Select(e => new new_director() { Id = e, new_directorId = e }).ToList();

            

            var directorRef = existingDirectorsById.FirstOrDefault().ToEntityReference();

            return directorRef;
        }

        public OptionSetValue GetDirectorFlagType(string DirectorSupplierFlagType)
        {
            int flagtypevalue = 0;
            if (!string.IsNullOrEmpty(DirectorSupplierFlagType))
            {
                switch (DirectorSupplierFlagType)
                {
                    case "DPSA":
                        flagtypevalue = (int)flagtype.DPSA;
                        break;
                    case "Restricted":
                        flagtypevalue = (int)flagtype.Restricted;
                        break;

                    case "DHA":
                        flagtypevalue = (int)flagtype.DHA;
                        break;
                }
            }
            return new OptionSetValue(flagtypevalue);
        }

        public List<nvi_supplierdirectorflag> CheckIfDirectorFlagExistInCrm(string directorFlagId)
        {
            if (directorFlagId == null)
            {
                return new List<nvi_supplierdirectorflag>();
            }

            var matchingDirectorFlags = groupedDirectorFlags[directorFlagId];

            if (matchingDirectorFlags.Count() == 0)
            {
                return new List<nvi_supplierdirectorflag>();
            }

            var existingDirectorFlagsById = matchingDirectorFlags.Select(d => new nvi_supplierdirectorflag { Id = d, nvi_supplierdirectorflagId = d }).ToList();

            return existingDirectorFlagsById;
        }

        public void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage)
        {
            SqlCommand sqlCmd = new SqlCommand("uspSaveErrorDetail", sqlConn);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.Add("@tblname", SqlDbType.NVarChar).Value = tblName;
            sqlCmd.Parameters.Add("@SupplierNumber", SqlDbType.NVarChar).Value = supplierNumber;
            sqlCmd.Parameters.Add("@Identifier", SqlDbType.UniqueIdentifier).Value = identifier;
            sqlCmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar).Value = transactionType;
            sqlCmd.Parameters.Add("@createdon", SqlDbType.DateTime).Value = DateTime.Now;
            sqlCmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = errorMessage;
            sqlCmd.ExecuteNonQuery();
        }
        public void updateMDDirectorDetails(SqlConnection sqlConn, Guid CRMDirectorId, string DirectorID)
        {
            try
            {
                SqlCommand sqlCmd = new SqlCommand("uspSaveMDDirectorDetails", sqlConn);
                sqlCmd.CommandType = CommandType.StoredProcedure;
                sqlCmd.Parameters.Add("@CRMDirectorID", SqlDbType.UniqueIdentifier).Value = CRMDirectorId;
                sqlCmd.Parameters.Add("@DirectorCode", SqlDbType.Int).Value = DirectorID;
                sqlCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} - Error in updateMDDirectorDetails", ex);

            }
        }


        public void CreateNew(nvi_supplierdirectorflag directorFlag)
        {
            var createReq = new CreateRequest
            {
                Target = directorFlag
            };

            createRequests.Add(createReq);
        }

        public void UpdateExisting(nvi_supplierdirectorflag director, List<nvi_supplierdirectorflag> existingDirectorFlags)
        {
            foreach (var d in existingDirectorFlags)
            {
                var updateDirector = director;
                updateDirector.Id = d.Id;
                updateDirector.nvi_supplierdirectorflagId = d.Id;

                var updateReq = new UpdateRequest
                {
                    Target = updateDirector
                };

                updateRequests.Add(updateReq);
            }
        }
    }
}
