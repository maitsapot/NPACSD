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
    public class AccreditationRepository: BaseRepository, IAccreditationRepository
    {

        List<KeyValuePair<string, Guid>> existingAccreditations = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedAccreditations;
        List<KeyValuePair<string, Guid>> existingAccreditationBodies = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedAccreditationBodies; 
        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;


        Dictionary<string, EntityReference> accreditationStatuses = new Dictionary<string, EntityReference>();


        enum accreditationstatus
        {
            Active = 1
            , Inactive = 2
            , Suspended = 3
            , Cancelled = 4
        }

        public AccreditationRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            Trace.WriteLine("Initializing Accreditation Repository");
            Trace.WriteLine($"{DateTime.Now}");
            service = organizationService;
            importType = ImportType.accreditation.ToString();
            stats = new RepoStatistics(importType);

            try
            {
                

                SetDateConfig();

                accreditationStatuses = GetAccreditationStatuses();

                existingAccreditations = GetExistingAccreditations();
                groupedAccreditations = existingAccreditations.ToLookup(a => a.Key, a => a.Value);

                existingAccreditationBodies = GetExistingAccreditationBodies();
                groupedAccreditationBodies = existingAccreditationBodies.ToLookup(a => a.Key, a => a.Value);

                existingSuppliers = GetExistingSupplierWithUniqueReferenceNumbers();
                groupedSuppliers = existingSuppliers.ToLookup(a => a.Key, a => a.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private Dictionary<string, EntityReference> GetAccreditationStatuses()
        {
            var accreditationQuery = new QueryExpression
            {
                EntityName = "nvi_accreditationstatus",
                ColumnSet = new ColumnSet("nvi_code", "nvi_accreditationstatusid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var accreditations = service.RetrieveMultiple(accreditationQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Accreditation Status Lookups cached");

            return accreditations;
        }

        private void SetDateConfig()
        {
            var dateConfig = GetImportDateConfiguration(service);
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_accreditationdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_accreditationstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_accreditationdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_accreditationenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<nvi_accreditation> FilterByDates(List<nvi_accreditation> crmAccreditations)
        {
            crmAccreditations =  crmAccreditations
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmAccreditations.Count} using dates");

            return crmAccreditations;
        }

        public async Task ImportAccreditations()
        {
            try
            {
                Trace.WriteLine("Fetching accreditations from CSD Database");
                var csdAccreditations = csdDatabase.uspGetMDSupplerAccreditation().ToList();

                stats.totalRecords = csdAccreditations.Count;
                Trace.WriteLine($"{stats.totalRecords} accreditations retrieved");

                Trace.WriteLine($"Mapping to local SupplierAccreditation objects");
                List<Objects.SupplierAccreditation> supplierAccreditations = MapStoredProcResultToSupplierAccreditations(csdAccreditations);

                int totalToBeMapped = supplierAccreditations.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_accreditation> crmAccreditations = supplierAccreditations.Select((a, index) => SetSupplierAccreditationInfo(a, index, totalToBeMapped)).ToList();

                crmAccreditations = crmAccreditations.Where(a => a != null).ToList();
                
                stats.mappingSuccessCount = crmAccreditations.Count;

                crmAccreditations = FilterByDates(crmAccreditations);

                stats.excludedByDate = stats.mappingSuccessCount - crmAccreditations.Count;

                crmAccreditations.ForEach(a =>
                {
                    var existingAccreditationByAccId = CheckIfSupplierAccreditationsExistInCRM((string)a["nvi_csdsupplieraccreditationid"]);

                    if (existingAccreditationByAccId.Count > 0)
                    {
                        UpdateExistingSupplierAccreditations(existingAccreditationByAccId, a);
                    }
                    else
                    {
                        CreateNew(a);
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

        public void CreateNew(nvi_accreditation acc)
        {
            var createReq = new CreateRequest
            {
                Target = acc
            };

            createRequests.Add(createReq);
        }

        private List<Objects.SupplierAccreditation> MapStoredProcResultToSupplierAccreditations(List<uspGetMDSupplerAccreditation_Result> csdAccreditations)
        {
            var accreditations = new List<Objects.SupplierAccreditation>();

            foreach (var inputRow in csdAccreditations)
            {
                Objects.SupplierAccreditation accreditation = new Objects.SupplierAccreditation();
                
                accreditation.AccreditationID = inputRow.AccreditationID;
                accreditation.AccreditationNumber = inputRow.AccreditationNumber;
                accreditation.CreatedDate = string.IsNullOrEmpty(inputRow.CreatedDate) ? (DateTime?)null : DateTime.Parse(inputRow.CreatedDate);
                accreditation.Description = inputRow.Description;
                accreditation.EditDate = string.IsNullOrEmpty(inputRow.EditDate) ? (DateTime?)null : DateTime.Parse(inputRow.EditDate);
                accreditation.ExpiryDate = string.IsNullOrEmpty(inputRow.ExpiryDate) ? (DateTime?)null : DateTime.Parse(inputRow.ExpiryDate);
                accreditation.IsActive = !string.IsNullOrEmpty(inputRow.IsActive) ? (inputRow.IsActive.Equals("1") || inputRow.IsActive.Equals("true")) : false;
                accreditation.IsVerified = string.IsNullOrEmpty(inputRow.IsVerified) ? false : (inputRow.IsVerified.Equals("1") || inputRow.IsVerified.Equals("true"));
                accreditation.LastDateModified = inputRow.LastDateModified;
                accreditation.LastVerificationDate = inputRow.LastVerificationDate;
                accreditation.RegistrationDate = string.IsNullOrEmpty(inputRow.RegistrationDate) ? (DateTime?)null : DateTime.Parse(inputRow.RegistrationDate);
                accreditation.StatusCode = inputRow.StatusCode;
                accreditation.SupplierAccreditationID = inputRow.SupplierAccreditationID;
                accreditation.UniqueRegistrationReferenceNumber = inputRow.UniqueRegistrationReferenceNumber;
                

                accreditations.Add(accreditation);
            }

            return accreditations;
        }

        private List<KeyValuePair<string, Guid>> GetExistingAccreditations()
        {
            Trace.WriteLine("Fetching existing accreditations");

            var accreditationsFromDb = crmDatabase.nvsp_GetExistingAccreditations().ToList();

            return accreditationsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_csdsupplieraccreditationid, e.nvi_accreditationId)).ToList();

            
        }

        private List<KeyValuePair<string, Guid>> GetExistingAccreditationBodies()
        {
            Trace.WriteLine("Fetching existing accreditation bodies");


            var accreditationsFromDb = crmDatabase.nvsp_GetExistingAccreditationBodies().ToList();

            return accreditationsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_accreditationbodycode, e.nvi_accreditationbodyid)).ToList();
            
        }

        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }

        public void CreateAccreditation(string AccreditationID, Guid accreditationId, nvi_accreditation supplierAccreditation)
        {

        }
        

        public List<nvi_accreditation> CheckIfSupplierAccreditationsExistInCRM(string accreditationID)
        {
            var matchingAccreditations = groupedAccreditations[accreditationID];

            var existingAccreditations = matchingAccreditations.Select(a => new nvi_accreditation() { Id = a, nvi_accreditationId = a }).ToList();

            return existingAccreditations;
        }



        public EntityReference GetAccreditationBodyReference(string accreditationCode)
        {
            var matchingAccreditationBodiess = groupedAccreditationBodies[accreditationCode];

            var existingAccreditationBodies = matchingAccreditationBodiess.Select(a => new EntityReference(nvi_accreditationbody.EntityLogicalName, a)).ToList();

            var accreditationBodyReference = existingAccreditationBodies.FirstOrDefault();

            return accreditationBodyReference;
        }

        public EntityReference GetSupplierReferenceFromUniqueRegistrationNumber(string uniqueRegistrationNumber)
        {
            var matchingSuppliers = groupedSuppliers[uniqueRegistrationNumber];

            var existingSuppliers = matchingSuppliers.Select(s => new EntityReference(Account.EntityLogicalName, s)).ToList();

            var supplierRef = existingSuppliers.FirstOrDefault();

            return supplierRef;
        }

        public nvi_accreditation SetSupplierAccreditationInfo(Objects.SupplierAccreditation cSDSupplierAccreditation, int index, int total)
        {
            try
            {
                if (index % 1000 == 0)
                {
                    Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
                }
                nvi_accreditation supplieraccreditaion = new nvi_accreditation();

                supplieraccreditaion.nvi_AccreditationBodyCode = string.IsNullOrEmpty(cSDSupplierAccreditation.AccreditationID) ? (int?)null : int.Parse(cSDSupplierAccreditation.AccreditationID);
                if (!string.IsNullOrEmpty(cSDSupplierAccreditation.AccreditationID))
                {
                    supplieraccreditaion.nvi_accreditationbodyId = GetAccreditationBodyReference(cSDSupplierAccreditation.AccreditationID);
                }
                supplieraccreditaion.nvi_AccreditationIDNumber = !string.IsNullOrEmpty(cSDSupplierAccreditation.AccreditationID) ? Convert.ToInt32(cSDSupplierAccreditation.AccreditationID) : (int?)null;
                supplieraccreditaion.nvi_AccreditationNumber = cSDSupplierAccreditation.AccreditationNumber;
                supplieraccreditaion.nvi_AccreditationStatusCode = cSDSupplierAccreditation.StatusCode;
                if (!string.IsNullOrEmpty(cSDSupplierAccreditation.StatusCode) && !string.IsNullOrWhiteSpace(cSDSupplierAccreditation.StatusCode) && accreditationStatuses.ContainsKey(cSDSupplierAccreditation.StatusCode))
                {
                    supplieraccreditaion["nvi_accreditationstatusid"] = accreditationStatuses[cSDSupplierAccreditation.StatusCode]; 
                }
                supplieraccreditaion.nvi_Createddate = cSDSupplierAccreditation.CreatedDate;
                supplieraccreditaion.nvi_Description = cSDSupplierAccreditation.Description;
                supplieraccreditaion.nvi_EditDate = cSDSupplierAccreditation.EditDate;
                supplieraccreditaion.nvi_ExpiryDate = cSDSupplierAccreditation.ExpiryDate;
                supplieraccreditaion.nvi_IsActive = cSDSupplierAccreditation.IsActive;
                supplieraccreditaion.nvi_IsVerified = cSDSupplierAccreditation.IsVerified;
                supplieraccreditaion.nvi_lastdatemodified = cSDSupplierAccreditation.LastDateModified;
                supplieraccreditaion.nvi_LastVerificationDate = cSDSupplierAccreditation.LastVerificationDate;
                supplieraccreditaion.nvi_name = GetName(cSDSupplierAccreditation.Description);
                supplieraccreditaion.nvi_RegistrationDate = cSDSupplierAccreditation.RegistrationDate;
                supplieraccreditaion["nvi_csdsupplieraccreditationid"] = cSDSupplierAccreditation.SupplierAccreditationID.ToString();
                supplieraccreditaion.nvi_StatusCode = (string.IsNullOrEmpty(cSDSupplierAccreditation.StatusCode) || string.IsNullOrWhiteSpace(cSDSupplierAccreditation.StatusCode)) ? (int?)null : int.Parse(cSDSupplierAccreditation.StatusCode);
                //Link Commodity Group to Supplier 

                if (!string.IsNullOrEmpty(cSDSupplierAccreditation.UniqueRegistrationReferenceNumber) && !string.IsNullOrWhiteSpace(cSDSupplierAccreditation.UniqueRegistrationReferenceNumber))
                {
                    supplieraccreditaion.nvi_supplierId = GetSupplierReferenceFromUniqueRegistrationNumber(cSDSupplierAccreditation.UniqueRegistrationReferenceNumber);
                }
                supplieraccreditaion.nvi_uniqueregistrationreferencenumber = cSDSupplierAccreditation.UniqueRegistrationReferenceNumber;

                return supplieraccreditaion;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"Unable to map accreditation {cSDSupplierAccreditation.AccreditationID} - {e.Message} - {e.StackTrace}");
                return null;
            }
        }

        private static string GetName(string description)
        {
            if (!string.IsNullOrEmpty(description) && !string.IsNullOrWhiteSpace(description))
            {
                return null;
            }

            if (description.Length > 450)
            {
                return description.Substring(0, 450);
            }

            return description;
        }

        private static OptionSetValue ConvertAccreditationStatus(string statusCode)
        {
            return (string.IsNullOrEmpty(statusCode) || string.IsNullOrWhiteSpace(statusCode)) ? null : new OptionSetValue(Convert.ToInt16(statusCode));
        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            if (string.IsNullOrWhiteSpace(uniqueRegistrationReferenceNumber))
            {
                return null;
            }

            EntityReference entityresults = new EntityReference();
            QueryExpression query = new QueryExpression("account");
            query.ColumnSet = new ColumnSet("nvi_uniqueregistrationreferencenumber");
            query.Criteria.AddCondition("nvi_uniqueregistrationreferencenumber", ConditionOperator.Equal, uniqueRegistrationReferenceNumber);

            EntityCollection results = service.RetrieveMultiple(query);

            return entityresults = results != null && results.Entities.Count > 0 ? results.Entities[0].ToEntityReference() : null;
        }

        public EntityReference GetSupplierAccreditationBodyByCode(string supplierAccreditationId)
        {
            
            EntityReference accredation = new EntityReference();

            QueryExpression query = new QueryExpression("nvi_accreditationbody");
            query.ColumnSet = new ColumnSet(true);
            query.Criteria.AddCondition("nvi_accreditationbodycode", ConditionOperator.Equal, supplierAccreditationId);

            EntityCollection results = service.RetrieveMultiple(query);

            return accredation = (results != null && results.Entities.Count > 0) ? results.Entities[0].ToEntityReference() : null;
        }

        private static void VerifyAccredidationId(string accreditationid)
        {
            try
            {
                int.Parse(accreditationid);
            }
            catch (Exception ex)
            {
                throw new ArgumentNullException($"Can't read accreditationid - {accreditationid}", ex);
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

        public void UpdateExistingSupplierAccreditations(List<nvi_accreditation> existingSupplierAccreditations, nvi_accreditation supplierAccreditation)
        {
            foreach (var accreditation in existingSupplierAccreditations)
            {
                var existingId = accreditation.Id;

                nvi_accreditation updateAccreditation = supplierAccreditation;
                updateAccreditation.Id = existingId;
                updateAccreditation.nvi_accreditationId = existingId;

                var updateRequest = new UpdateRequest
                {
                    Target = updateAccreditation
                };

                updateRequests.Add(updateRequest);
            }
        }

    }
}
