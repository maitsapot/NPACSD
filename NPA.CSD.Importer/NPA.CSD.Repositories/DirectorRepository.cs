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
    public class DirectorRepository: BaseRepository,IDirectorRepository
    {
        List<KeyValuePair<string, Guid>> existingDirectors = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedDirectors;

        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;

        Dictionary<string, EntityReference> countries = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> idtypecodes = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> directorStatuses = new Dictionary<string, EntityReference>();//nvi_directortype
        Dictionary<string, EntityReference> directorTypes = new Dictionary<string, EntityReference>();

        public DirectorRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializting the Director Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.director.ToString();
                stats = new RepoStatistics(importType);

                SetDateConfig();

                countries = GetExistingCountries();
                directorStatuses = GetExistingDirectorStatus();
                directorTypes = GetExistingDirectorTypes();
                idtypecodes = GetIdTypeCodes();

                existingDirectors = GetExistingDirectors();
                groupedDirectors = existingDirectors.ToLookup(c => c.Key, c => c.Value);

                existingSuppliers = GetExistingSupplierWithUniqueReferenceNumbers();
                groupedSuppliers = existingSuppliers.ToLookup(a => a.Key, a => a.Value);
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
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_directordefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_directorstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_directordefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_directorenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<new_director> FilterByDates(List<new_director> crmDirectors)
        {
            crmDirectors = crmDirectors
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmDirectors.Count} using dates");

            return crmDirectors;
        }

        private Dictionary<string, EntityReference> GetIdTypeCodes()
        {
            var idTypeQuery = new QueryExpression
            {
                EntityName = nvi_idtypeid.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_code", "nvi_idtypeidid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_code", ConditionOperator.NotEqual, string.Empty)
                    }
                },
                Distinct = true
            };

            var idTypes = service.RetrieveMultiple(idTypeQuery).Entities.ToList();
                
            var types = idTypes.ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Id Type Lookups cached");

            return types;

        }

        private List<KeyValuePair<string, Guid>> GetExistingDirectors()
        {
            Trace.WriteLine("Fetching existing Directors");

            var directrorsFromDb = crmDatabase.nvsp_GetExistingSupplierDirectorsForCache().ToList();

            return directrorsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_supplierdirectorcode, e.new_directorid)).ToList();
        }

        public async Task ImportDirectors()
        {
            try
            {
                Trace.WriteLine("Fetching Directors from CSD Database");
                var csdDirectors = csdDatabase.uspGetDirectorDetails().ToList();
                stats.totalRecords = csdDirectors.Count;
                Trace.WriteLine($"{stats.totalRecords} Suppliers retrieved");

                Trace.WriteLine($"Mapping to local SupplierAccount objects");
                List<Objects.SupplierDirector> supplierDirectors = MapStoredProcResultToSupplierDirectors(csdDirectors);

                int total = supplierDirectors.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<new_director> crmDirectors = supplierDirectors.Select((d, index) => SetDirectorInformation(d, index, total)).ToList();

                crmDirectors = crmDirectors.Where(d => d != null).ToList();
                
                stats.mappingSuccessCount = crmDirectors.Count;

                crmDirectors = FilterByDates(crmDirectors);

                stats.excludedByDate = stats.mappingSuccessCount - crmDirectors.Count;

                crmDirectors.ForEach(director =>
                {
                    var existingDirectorsById = CheckIfDirectorExistInCrm(director.nvi_supplierdirectorcode);

                    if (existingDirectorsById.Count > 0)
                    {
                        UpdateExistingDirectors(director, existingDirectorsById);
                    }
                    else
                    {
                        CreateNew(director);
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

        private List<Objects.SupplierDirector> MapStoredProcResultToSupplierDirectors(List<uspGetDirectorDetails_Result> csdDirectors)
        {
            var directors = new List<Objects.SupplierDirector>();


            foreach (var cSDDirector in csdDirectors)
            {
                try
                {
                    var supplierDirector = new Objects.SupplierDirector
                    {
                        AppointmentDate = CheckNullableDateTime(cSDDirector.AppointmentDate),
                        CellphoneNumber = cSDDirector.CellphoneNumber,
                        CountryTypeCodeID = cSDDirector.CountryTypeCode,
                        DirectorId = CheckNullableInt(cSDDirector.DirectorID),
                        DirectorStatusTypeCodeId = cSDDirector.DirectorStatusTypeCode,

                        Email = cSDDirector.Email,
                        EthnicGroupCode = cSDDirector.EthnicGroupCode,
                        ForeignIdNumber = cSDDirector.ForeignIDNumber,
                        ForeignPassportNumber = cSDDirector.ForeignPassportNumber,
                        FullName = string.Empty,
                        Gender = cSDDirector.GenderCode,
                        IdentityNumber = cSDDirector.SAIDNumber,
                        IdTypeCodeId = cSDDirector.IDTypeCode,
                        ImportDate = DateTime.Now,
                        Intials = string.Empty,
                        IsActive = CheckNullableBool(cSDDirector.IsActive),
                        IsOwner = CheckNullableBool(cSDDirector.IsOwner),
                        LastDateModified = cSDDirector.LastDateModified ?? new DateTime(),
                        LastVerificationDate = CheckNullableDateTime(cSDDirector.LastVerificationDate),
                        Name = cSDDirector.Name,
                        OwnershipPercentage = cSDDirector.OwnershipPercentage,
                        PassportNumber = cSDDirector.ForeignPassportNumber,
                        SuplierFlagValue = CheckNullableBool(cSDDirector.IsOwner),
                        SupplierDirectorCode = cSDDirector.SupplierDirectorID.ToString(),
                        SupplierFlagLastVerificationDate = CheckNullableDateTime(cSDDirector.LastVerificationDate),
                        Surname = cSDDirector.Surname,
                        UniqueRegistrationReferenceNumber = cSDDirector.UniqueRegistrationReferenceNumber,
                        WorkPermitNumber = cSDDirector.WorkPermitNumber
                    };

                    directors.Add(supplierDirector);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return directors;
        }

        private static int? CheckNullableInt(string targetInt)
        {
            try
            {
                return string.IsNullOrEmpty(targetInt) ? null : (int?)int.Parse(targetInt);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"'{targetInt}' not in correct format - {ex.Message}", ex);
            }
        }

        private static DateTime? CheckNullableDateTime(string targetDate)
        {
            try
            {
                return string.IsNullOrEmpty(targetDate) ? null : (DateTime?)DateTime.Parse(targetDate);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"'{targetDate}' not in correct format - {ex.Message}", ex);
            }
        }

        private static bool CheckNullableBool(string target)
        {
            try
            {
                return string.IsNullOrEmpty(target) ? false : (target.Equals("1") || target.Equals("true"));
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"'{target}' not in correct format - {ex.Message}", ex);
            }
        }

        private Dictionary<string, EntityReference> GetExistingDirectorTypes()
        {
            var directoryTypesQuery = new QueryExpression
            {
                EntityName = nvi_directortype.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_code", "nvi_directortypeid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_code", ConditionOperator.NotEqual, string.Empty)
                    }
                },
                Distinct = true
            };

            var directorTypes = service.RetrieveMultiple(directoryTypesQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Director Types Lookups cached");

            return directorTypes;
        }

        private Dictionary<string, EntityReference> GetExistingDirectorStatus()
        {
            

            var directoryStatusQuery = new QueryExpression
            {
                EntityName = nvi_directorstatus.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_code", "nvi_directorstatusid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_code", ConditionOperator.NotEqual, string.Empty)
                    }
                },
                Distinct = true
            };

            var directorStatuses = service.RetrieveMultiple(directoryStatusQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Director Statuses Lookups cached");

            return directorStatuses;
        }

        private Dictionary<string, EntityReference> GetExistingCountries()
        {
            var countryOfOriginTypeQuery = new QueryExpression
            {
                EntityName = "nvi_countryoforigin",
                ColumnSet = new ColumnSet("nvi_code", "nvi_countryoforiginid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_code", ConditionOperator.NotEqual, string.Empty)
                    }
                },
                Distinct = true
            };

            var countriesOfOrigin = service.RetrieveMultiple(countryOfOriginTypeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Country of Origin Lookups cached");

            return countriesOfOrigin;
        }

        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }


        private List<KeyValuePair<string, Guid>> GetExistingSupplierDirectorFlags()
        {
            Trace.WriteLine("Fetching existing Directors");

            var directorFlags = new EntityCollection();

            

            var directorFlagsQuery = new QueryExpression
            {
                EntityName = nvi_supplierdirectorflag.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_directorid", "nvi_supplierdirectorflagid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_directorid", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_directorid", ConditionOperator.NotEqual, string.Empty)
                    }
                }
            };

            int pageNumber = 1;
            RetrieveMultipleRequest multiRequest;
            RetrieveMultipleResponse multiResponse = new RetrieveMultipleResponse();

            do
            {
                directorFlagsQuery.PageInfo.Count = 5000;
                directorFlagsQuery.PageInfo.PagingCookie = (pageNumber == 1) ? null : multiResponse.EntityCollection.PagingCookie;
                directorFlagsQuery.PageInfo.PageNumber = pageNumber++;

                multiRequest = new RetrieveMultipleRequest();
                multiRequest.Query = directorFlagsQuery;
                multiResponse = (RetrieveMultipleResponse)service.Execute(multiRequest);

                directorFlags.Entities.AddRange(multiResponse.EntityCollection.Entities);
                Trace.WriteLine($"{directorFlags.Entities.Count} existing director flags found");
            }
            while (multiResponse.EntityCollection.MoreRecords);

            return directorFlags.Entities.Select(e => new KeyValuePair<string, Guid>(e["nvi_directorid"] as string, e.Id)).ToList();
        }

        enum enthnicgroup
        {
            BlackAfrican = 1
        , Indian = 2
        , Coloured = 3
        , Asian = 4
        , White = 5
        }

        public new_director SetDirectorInformation(Objects.SupplierDirector CSDDirector, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }
            try
            {
                new_director director = new new_director();
                //Lookups


                // Link Supplier Record to Director.
                EntityReference supplier = !string.IsNullOrEmpty(CSDDirector.UniqueRegistrationReferenceNumber) ? GetSupplierEntityOnCRM(CSDDirector.UniqueRegistrationReferenceNumber) : null;

                director.new_FullName = string.Format("{0} {1}", CSDDirector.Name, CSDDirector.Surname);
                director.new_name = director.new_FullName;
                director.new_IdentityNumber = CSDDirector.IdentityNumber;
                director.new_ImportDate = CSDDirector.ImportDate != null ? CSDDirector.ImportDate.ToString() : null;
                director.new_Initials = !string.IsNullOrEmpty(CSDDirector.Name) ? CSDDirector.Name[0].ToString() : null;
                director.new_PassportNumber = CSDDirector.PassportNumber;
                director.new_Surname = CSDDirector.Surname;
                director.nvi_AppointmentDate = CSDDirector.AppointmentDate;
                director.nvi_CellphoneNumber = CSDDirector.CellphoneNumber;

                if (!string.IsNullOrEmpty(CSDDirector.CountryTypeCodeID))
                {
                    director.nvi_countrytypecodeId = countries[CSDDirector.CountryTypeCodeID];
                }
                director.nvi_DirectorID = CSDDirector.DirectorId;


                if (!string.IsNullOrEmpty(CSDDirector.DirectorStatusTypeCodeId))
                {
                    director.nvi_directorstatustypecodeId = directorStatuses[CSDDirector.DirectorStatusTypeCodeId];
                }

                if (!string.IsNullOrEmpty(CSDDirector.DirectorStatusTypeCodeId))
                {
                    director.nvi_directortypesId = directorTypes[CSDDirector.DirectorStatusTypeCodeId];
                }

                director.nvi_Email = CSDDirector.Email;


                var ethnicgroup = GetEthnicgroupValue(CSDDirector);
                director.nvi_ethnicgroupcodeo = ethnicgroup != null ? new OptionSetValue((int)ethnicgroup) : null;
                director["nvi_foreignidnumber"] = CSDDirector.ForeignIdNumber;
                director["nvi_foreignpassport"] = CSDDirector.ForeignPassportNumber;
                director.nvi_gender = GetGender(CSDDirector);


                if (!string.IsNullOrEmpty(CSDDirector.IdTypeCodeId))
                {
                    director.nvi_idtypecodeId = idtypecodes[CSDDirector.IdTypeCodeId];
                }

                director.nvi_IsActive = CSDDirector.IsActive;
                director.nvi_IsOwner = CSDDirector.IsOwner;
                director.nvi_lastdatemodified = CSDDirector.LastDateModified;
                director.nvi_LastVerificationDate = CSDDirector.LastVerificationDate;
                director.nvi_OwnershipPercentage = CSDDirector.OwnershipPercentage;
                director.nvi_supplierdirectorcode = CSDDirector.SupplierDirectorCode;

                //Link Commodity Group to Supplier 
                if (supplier != null && supplier.Id != Guid.Empty)
                {
                    director.nvi_supplierId = supplier;
                }

                director.nvi_uniqueRegistrationreferencenumber = CSDDirector.UniqueRegistrationReferenceNumber;// Link Director to supplier contact
                director.nvi_WorkPermitNumber = CSDDirector.WorkPermitNumber;

                return director;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                return null;
            }
        }

        private static bool? GetGender(Objects.SupplierDirector CSDDirector)
        {
            return CSDDirector.Gender != null ? (CSDDirector.Gender.Equals("F") ? true : false) : (bool?)null;
        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            var matchingSuppliers = groupedSuppliers[uniqueRegistrationReferenceNumber];

            if (matchingSuppliers.Count() == 0)
            {
                return null;
            }

            var existingSuppliersByRef = matchingSuppliers.Select(s => new Account() { Id = s, AccountId = s }).ToList();

            var supplierRef = existingSuppliersByRef.FirstOrDefault();

            return supplierRef.ToEntityReference();
        }

        public EntityReference GetLinkedRecordOnCRM(string code, string entityname)
        {
            QueryExpression qry = new QueryExpression(entityname);
            ColumnSet columns = new ColumnSet("nvi_code");
            qry.Criteria.AddCondition(new ConditionExpression("nvi_code", ConditionOperator.Equal, code));

            EntityCollection entityColl = service.RetrieveMultiple(qry);

            return entityColl.Entities[0].ToEntityReference();
        }

        public int? GetEthnicgroupValue(Objects.SupplierDirector CSDDirector)
        {
            int? returnInt = null;

            switch (CSDDirector.EthnicGroupCode)
            {
                case "B":
                case "b":
                    returnInt = (int)enthnicgroup.BlackAfrican;
                    break;
                case "I":
                case "i":
                    returnInt = (int)enthnicgroup.Indian;
                    break;
                case "C":
                case "c":
                    returnInt = (int)enthnicgroup.Coloured;
                    break;
                case "A":
                case "a":
                    returnInt = (int)enthnicgroup.Asian;
                    break;
                case "W":
                case "w":
                    returnInt = (int)enthnicgroup.White;
                    break;
                default:
                    break;
            }

            return returnInt;
        }


        public List<new_director> CheckIfDirectorExistInCrm(string DirectorID)
        {
            if (string.IsNullOrEmpty(DirectorID))
            {
                return new List<new_director>();
            }

            

            var matchingDirectors = groupedDirectors[DirectorID];

            var existingDirectorsById = matchingDirectors.Select(e => new new_director() { Id = e, new_directorId = e }).ToList();

            return existingDirectorsById;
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
            SqlCommand sqlCmd = new SqlCommand("uspSaveMDDirectorDetails", sqlConn);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.Add("@CRMDirectorID", SqlDbType.UniqueIdentifier).Value = CRMDirectorId;
            sqlCmd.Parameters.Add("@DirectorCode", SqlDbType.Int).Value = DirectorID;
            sqlCmd.ExecuteNonQuery();
        }

        public void CreateNew(new_director director)
        {
            var createRequest = new CreateRequest
            {
                Target = director
            };

            createRequests.Add(createRequest);

            
        }

        public void UpdateExistingDirectors(new_director director, List<new_director> directorExist)
        {
            foreach (new_director directorentity in directorExist)
            {
                var existingId = directorentity.Id;
                var updateDirector = director;
                updateDirector.Id = existingId;
                updateDirector.new_directorId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateDirector
                };

                updateRequests.Add(updateReq);
            }
        }
    }
}
