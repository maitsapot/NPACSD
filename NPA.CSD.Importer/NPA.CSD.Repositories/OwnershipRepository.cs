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
    public class OwnershipRepository : BaseRepository, IOwnershipRepository
    {
        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;

        List<KeyValuePair<string, Guid>> existingOwners = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedOwners;

        public OwnershipRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Ownership Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.ownership.ToString();
                stats = new RepoStatistics(importType);
                SetDateConfig();

                existingSuppliers = GetExistingSupplierWithUniqueReferenceNumbers();
                groupedSuppliers = existingSuppliers.ToLookup(a => a.Key, a => a.Value);

                existingOwners = GetExistingOwners();
                groupedOwners = existingOwners.ToLookup(a => a.Key, a => a.Value);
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
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_ownershipdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_ownershipstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_ownershipdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_ownershipenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<nvi_ownershipnonnaturals> FilterByDates(List<nvi_ownershipnonnaturals> crmOwnerships)
        {
            crmOwnerships = crmOwnerships
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmOwnerships.Count} using dates");

            return crmOwnerships;
        }

        public async Task ImportOwnership()
        {
            try
            {
                Trace.WriteLine("Fetching Ownership from CSD Database");
                var csdOwners = csdDatabase.uspGetMDOwnershipNonNaturals().ToList();
                stats.totalRecords = csdOwners.Count;
                Trace.WriteLine($"{stats.totalRecords} Ownership records retrieved");

                Trace.WriteLine($"Mapping to local Ownership objects");
                List<Ownership> ownershipRecords = MapStoredProcResultToOwnership(csdOwners);

                int total = ownershipRecords.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_ownershipnonnaturals> crmOwners = ownershipRecords.Select((owner, index) => SetSupplierOwnershipNonNaturals(owner, index, total)).ToList();

                crmOwners = crmOwners.Where(owner => owner != null).ToList();
                
                stats.mappingSuccessCount = crmOwners.Count;

                crmOwners = FilterByDates(crmOwners);

                stats.excludedByDate = stats.mappingSuccessCount - crmOwners.Count;

                crmOwners.ForEach(owner =>
                {
                    var ownershipReferenceKey = owner["nvi_supplierownershipnonnaturalid"] as string;

                    var existingOwnersById = CheckIfSupplierOwnershipNonNaturalsExistInCRM(ownershipReferenceKey);

                    if (existingOwnersById.Count > 0)
                    {
                        UpdateExisting(owner, existingOwnersById);
                    }
                    else
                    {
                        CreateNew(owner);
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

        private List<Ownership> MapStoredProcResultToOwnership(List<uspGetMDOwnershipNonNaturals_Result> csdOwners)
        {
            var owners = new List<Ownership>();

            foreach (var cSDSupplierOwnershipNonNaturals in csdOwners)
            {
                try
                {
                    Ownership ownership = new Ownership
                    {
                        CreatedDate = string.IsNullOrEmpty(cSDSupplierOwnershipNonNaturals.CreatedDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(cSDSupplierOwnershipNonNaturals.CreatedDate),
                        EditDate = string.IsNullOrEmpty(cSDSupplierOwnershipNonNaturals.EditDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(cSDSupplierOwnershipNonNaturals.EditDate),
                        IsActive = string.IsNullOrEmpty(cSDSupplierOwnershipNonNaturals.IsActive) ? (bool?)null : (bool?)(cSDSupplierOwnershipNonNaturals.IsActive.Equals("1") || cSDSupplierOwnershipNonNaturals.IsActive.Equals("true")),
                        LastDateModified = cSDSupplierOwnershipNonNaturals.LastDateModified,
                        LegalName = cSDSupplierOwnershipNonNaturals.LegalName,
                        Name = cSDSupplierOwnershipNonNaturals.TradingName,
                        OwnershipNonNaturalId = string.IsNullOrEmpty(cSDSupplierOwnershipNonNaturals.OwnershipNonNaturalID) ? (int?)null : int.Parse(cSDSupplierOwnershipNonNaturals.OwnershipNonNaturalID),
                        ShareInterestPercentage = string.IsNullOrEmpty(cSDSupplierOwnershipNonNaturals.SharesInterestPercentage) ? (decimal?)null : decimal.Parse(cSDSupplierOwnershipNonNaturals.SharesInterestPercentage),
                        SupplierOwnershipNonNaturalID = cSDSupplierOwnershipNonNaturals.SupplierOwnershipNonNaturalID.ToString(),

                        SupplierNumber = cSDSupplierOwnershipNonNaturals.SupplierNumber,
                        TradingName = cSDSupplierOwnershipNonNaturals.TradingName,
                        UniqueRegistrationReferenceNumber = cSDSupplierOwnershipNonNaturals.UniqueRegistrationReferenceNumber
                    };

                    owners.Add(ownership);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                } 
            }

            return owners;
        }

        private List<KeyValuePair<string, Guid>> GetExistingOwners()
        {
            Trace.WriteLine("Fetching existing Owners");

            var ownersFromDb = crmDatabase.nvsp_GetExistingOwnershipNonNaturals().ToList();

            return ownersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_supplierownershipnonnaturalid, e.nvi_ownershipnonnaturalsId)).ToList();
        }

        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }


        public List<nvi_ownershipnonnaturals> CheckIfSupplierOwnershipNonNaturalsExistInCRM(string supplierNonNaturalId)
        {
            if (string.IsNullOrEmpty(supplierNonNaturalId))
            {
                return new List<nvi_ownershipnonnaturals>();
            }

            var matchingOwners = groupedOwners[supplierNonNaturalId];

            if (matchingOwners.Count() == 0)
            {
                return new List<nvi_ownershipnonnaturals>();
            }

            return matchingOwners.Select(m => new nvi_ownershipnonnaturals() { Id = m, nvi_ownershipnonnaturalsId = m}).ToList();
        }

        public nvi_ownershipnonnaturals SetSupplierOwnershipNonNaturals(Ownership cSDSupplierOwnershipNonNaturals, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }
            try
            {
                nvi_ownershipnonnaturals supplierownershipnonnaturals = new nvi_ownershipnonnaturals();

                EntityReference supplier = GetSupplierEntityOnCRM(cSDSupplierOwnershipNonNaturals.UniqueRegistrationReferenceNumber);


                supplierownershipnonnaturals.nvi_CreatedDate = cSDSupplierOwnershipNonNaturals.CreatedDate;
                supplierownershipnonnaturals.nvi_EditDate = cSDSupplierOwnershipNonNaturals.EditDate;
                supplierownershipnonnaturals.nvi_IsActive = cSDSupplierOwnershipNonNaturals.IsActive;
                supplierownershipnonnaturals.nvi_lastdatemodified = cSDSupplierOwnershipNonNaturals.LastDateModified;
                supplierownershipnonnaturals.nvi_LegalName = cSDSupplierOwnershipNonNaturals.LegalName;
                supplierownershipnonnaturals.nvi_OwnershipNonNaturalID = cSDSupplierOwnershipNonNaturals.OwnershipNonNaturalId;
                supplierownershipnonnaturals.nvi_ShareInterestPercentage = cSDSupplierOwnershipNonNaturals.ShareInterestPercentage;

                //Link Commodity Group to Supplier 
                if (supplier != null && supplier.Id != Guid.Empty)
                {
                    supplierownershipnonnaturals.nvi_supplierId = supplier;
                }
                supplierownershipnonnaturals.nvi_SupplierNumber = cSDSupplierOwnershipNonNaturals.SupplierNumber;
                supplierownershipnonnaturals.nvi_TradingName = cSDSupplierOwnershipNonNaturals.TradingName;
                supplierownershipnonnaturals.nvi_uniqueregistrationreferencenumber = cSDSupplierOwnershipNonNaturals.UniqueRegistrationReferenceNumber;
                supplierownershipnonnaturals["nvi_supplierownershipnonnaturalid"] = cSDSupplierOwnershipNonNaturals.SupplierOwnershipNonNaturalID;


                return supplierownershipnonnaturals;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return null;
            }
        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            if (string.IsNullOrEmpty(uniqueRegistrationReferenceNumber))
            {
                return null;
            }

            var matchingSuppliers = groupedSuppliers[uniqueRegistrationReferenceNumber];

            var existingSuppliersById = matchingSuppliers.Select(m => new Account() { Id = m, AccountId = m }).ToList();

            var supplier = existingSuppliersById.FirstOrDefault();

            if (supplier != null)
            {
                return supplier.ToEntityReference();
            }
            else
            {
                return null;
            }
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

        public Guid CreateNew(SqlConnection sqlConn, Objects.Ownership CSDSupplierOwnershipNonNaturals, nvi_ownershipnonnaturals supplierownershipnonnaturals)
        {
            Guid supplierownershipnonnaturalId = new Guid();

            try
            {
                supplierownershipnonnaturalId = service.Create(supplierownershipnonnaturals);

            }
            catch (Exception ex)
            {
                InsertErrorRow(sqlConn,"nvi_ownershipnonnaturals", CSDSupplierOwnershipNonNaturals.OwnershipNonNaturalId.ToString(), supplierownershipnonnaturals.Id, "insert", ex.Message + "CSD Record : " + CSDSupplierOwnershipNonNaturals.OwnershipNonNaturalId);
            }

            return supplierownershipnonnaturalId;
        }

        public void UpdateExisting(nvi_ownershipnonnaturals owner, List<nvi_ownershipnonnaturals> existingOwners)
        {
            foreach (var existingOwner in existingOwners)
            {
                var updateOwner = owner;

                updateOwner.Id = existingOwner.Id;
                updateOwner.nvi_ownershipnonnaturalsId = existingOwner.Id;

                var updateReq = new UpdateRequest
                {
                    Target = updateOwner
                };

                updateRequests.Add(updateReq);
            }
        }

        public void CreateNew(nvi_ownershipnonnaturals owner)
        {
            var createReq = new CreateRequest
            {
                Target = owner
            };

            createRequests.Add(createReq);
        }
    }
}
