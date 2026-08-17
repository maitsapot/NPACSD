using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class CommodityClassRepository : BaseRepository, ICommodityClassRepository
    {
        List<KeyValuePair<string, Guid>> existingCommmodityClasses = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedCommmodityClasses;

        List<KeyValuePair<string, Guid>> existingFamilies = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedFamilies;

        public CommodityClassRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializign Commodity Class Repo");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.commodityclass.ToString();
                stats = new RepoStatistics(importType);

                existingCommmodityClasses = GetExistingCommodityClasses();
                groupedCommmodityClasses = existingCommmodityClasses.ToLookup(c => c.Key, c => c.Value);

                existingFamilies = GetExistingFamilies();
                groupedFamilies = existingFamilies.ToLookup(f => f.Key, f => f.Value);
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
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_commodityclassdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_commodityclassstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_commodityclassdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_commodityclassenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<KeyValuePair<string, Guid>> GetExistingFamilies()
        {
            Trace.WriteLine("Fetching existing Commodity Families");

            var families = new EntityCollection();

            

            var familyQuery = new QueryExpression
            {
                EntityName = nvi_family.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_commodityfamilyid", "nvi_familyid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_commodityfamilyid", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_commodityfamilyid", ConditionOperator.NotEqual, string.Empty)
                    }
                }
            };

            int pageNumber = 1;
            RetrieveMultipleRequest multiRequest;
            RetrieveMultipleResponse multiResponse = new RetrieveMultipleResponse();

            do
            {
                familyQuery.PageInfo.Count = 5000;
                familyQuery.PageInfo.PagingCookie = (pageNumber == 1) ? null : multiResponse.EntityCollection.PagingCookie;
                familyQuery.PageInfo.PageNumber = pageNumber++;

                multiRequest = new RetrieveMultipleRequest();
                multiRequest.Query = familyQuery;
                multiResponse = (RetrieveMultipleResponse)service.Execute(multiRequest);

                families.Entities.AddRange(multiResponse.EntityCollection.Entities);
                Trace.WriteLine($"{families.Entities.Count} existing families found");
            }
            while (multiResponse.EntityCollection.MoreRecords);

            return families.Entities.Select(e => new KeyValuePair<string, Guid>(e["nvi_commodityfamilyid"] as string, e.Id)).ToList();
        }

        private List<KeyValuePair<string, Guid>> GetExistingCommodityClasses()
        {
            var commodityClasses = new EntityCollection();

            

            var commodityClassQuery = new QueryExpression
            {
                EntityName = nvi_class.EntityLogicalName,
                ColumnSet = new ColumnSet("nvi_commodityclassid", "nvi_classid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_commodityclassid", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_commodityclassid", ConditionOperator.NotEqual, string.Empty)
                    }
                }
            };

            int pageNumber = 1;
            RetrieveMultipleRequest multiRequest;
            RetrieveMultipleResponse multiResponse = new RetrieveMultipleResponse();

            do
            {
                commodityClassQuery.PageInfo.Count = 5000;
                commodityClassQuery.PageInfo.PagingCookie = (pageNumber == 1) ? null : multiResponse.EntityCollection.PagingCookie;
                commodityClassQuery.PageInfo.PageNumber = pageNumber++;

                multiRequest = new RetrieveMultipleRequest();
                multiRequest.Query = commodityClassQuery;
                multiResponse = (RetrieveMultipleResponse)service.Execute(multiRequest);

                commodityClasses.Entities.AddRange(multiResponse.EntityCollection.Entities);
                Trace.WriteLine($"{commodityClasses.Entities.Count} existing commodity classes found");
            }
            while (multiResponse.EntityCollection.MoreRecords);

            return commodityClasses.Entities.Select(e => new KeyValuePair<string, Guid>(e["nvi_commodityclassid"] as string, e.Id)).ToList();

        }

        public async Task ImportCommodityClasses()
        {
            try
            {
                Trace.WriteLine("Fetching commmodity classes from CSD Database");
                var csdClasses = csdDatabase.uspGetCommodityClass().ToList();

                stats.totalRecords = csdClasses.Count;
                Trace.WriteLine($"{stats.totalRecords} commmodity classes retrieved");

                Trace.WriteLine($"Mapping to local Commodity Class objects");
                List<Objects.CommodityClass> csdCommodityClasses = MapStoredProcResultsToCommodityClasses(csdClasses);

                int total = csdCommodityClasses.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_class> crmCommodityClasses = csdCommodityClasses.Select((f, index) => SetCommodityClass(f, index, total)).ToList();

                crmCommodityClasses = crmCommodityClasses.Where(c => c != null).ToList();
                
                stats.mappingSuccessCount = crmCommodityClasses.Count;
                stats.excludedByDate = 0;

                crmCommodityClasses.ForEach(comClass =>
                {
                    var existingComClassesById = CheckIfCommodityClassExists(comClass.nvi_commodityclassid);

                    if (existingComClassesById.Count > 0)
                    {
                        UpdateExistignCommodityClasses(comClass, existingComClassesById);
                    }
                    else
                    {
                        CreateNew(comClass);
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

        public void UpdateExistignCommodityClasses(nvi_class comClass, List<nvi_class> existingComClasses)
        {
            foreach (var existingClass in existingComClasses)
            {
                var existingId = existingClass.Id;

                nvi_class updateClass = comClass;
                updateClass.Id = existingId;
                updateClass.nvi_classId = existingId;

                UpdateRequest updateReq = new UpdateRequest
                {
                    Target = updateClass
                };

                updateRequests.Add(updateReq);
            }
        }

        public nvi_class SetCommodityClass(CommodityClass csdCommodityClass, int index, int total)
        {
            try
            {
                if (index % 10000 == 0)
                {
                    Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
                }
                var comClass = new nvi_class();

                comClass.nvi_code = csdCommodityClass.Code;
                comClass.nvi_commodityclassid = csdCommodityClass.CommodityId.ToString();
                comClass.nvi_commodityfamilyid = csdCommodityClass.CommodityFamilyId.ToString();
                comClass.nvi_effectivedate = csdCommodityClass.EffectiveDate;
                comClass.nvi_isactive = csdCommodityClass.IsActive;
                comClass.nvi_name = csdCommodityClass.CommodityName;

                if (csdCommodityClass.CommodityFamilyId != 0)
                {
                    comClass.nvi_mdfamilyId = GetFamilyReferenceById(csdCommodityClass.CommodityFamilyId);
                }


                return comClass;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"Unable to map commodity class {csdCommodityClass.ClassId} - {e.Message} - {e.StackTrace}");
                return null;
            }
        }

        private List<CommodityClass> MapStoredProcResultsToCommodityClasses(List<uspGetCommodityClass_Result> csdClasses)
        {
            var classes = new List<CommodityClass>();

            foreach (var inputRow in csdClasses)
            {
                var cls = new CommodityClass
                {
                    ClassId = inputRow.CommodityClassID ?? 0,
                    Code = inputRow.Code,
                    CommodityId = inputRow.CommodityClassID ?? 0,
                    CommodityName = inputRow.Name,
                    EffectiveDate = string.IsNullOrEmpty(inputRow.EffectiveDate) ? (DateTime?)null : DateTime.Parse(inputRow.EffectiveDate),
                    IsActive = !string.IsNullOrEmpty(inputRow.IsActive) ? (inputRow.IsActive.Equals("1") || inputRow.IsActive.ToLower().Equals("true")) : (bool?)null,
                    CommodityFamilyId = inputRow.FamilyID ?? 0
                };

                classes.Add(cls);
            }

            return classes;
        }

        private List<CommodityFamily> MapStoredProcResultsToCommodityFamilies(List<uspGetCommodityFamily_Result> csdFamilies)
        {
            var families = new List<CommodityFamily>();

            foreach (var Family in csdFamilies)
            {
                var comFam = new CommodityFamily()
                {
                    Code = Family.Code,
                    EffectiveDate = string.IsNullOrEmpty(Family.EffectiveDate) ? null : (DateTime?)DateTime.Parse(Family.EffectiveDate),
                    FamilyId = Family.MDCommodityFamilyID.ToString(),
                    IsActive = string.IsNullOrEmpty(Family.IsActive) ? (bool?)null : (Family.IsActive.Equals("1") || Family.IsActive.ToLower().Equals("true")),
                    Name = Family.Name,
                    SegmentId = Family.SegmentID
                };

                families.Add(comFam);
            }

            return families;
        }

        public List<nvi_class> CheckIfCommodityClassExists(string CommodityId)
        {
            var matchingCommodityClasses = groupedCommmodityClasses[CommodityId];

            var existingCommClasses = matchingCommodityClasses.Select(cc => new nvi_class() { Id = cc, nvi_classId = cc }).ToList();

            return existingCommClasses;
        }

        public void CreateNew(nvi_class commodity)
        {
            var createReq = new CreateRequest
            {
                Target = commodity
            };

            createRequests.Add(createReq);
        }

        public EntityReference GetFamilyReferenceById(int familyId)
        {
            var matchingFamilies = groupedFamilies[familyId.ToString()];

            var existingFamilies = matchingFamilies.Select(f => new nvi_family() { Id = f, nvi_familyId = f }).ToList();

            if (existingFamilies.Count == 0)
            {
                return null;
            }

            var familyRef = existingFamilies.FirstOrDefault().ToEntityReference();

            return familyRef;
        }

        public void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage)
        {
            using (var sqlCmd = new SqlCommand("uspSaveErrorDetail", sqlConn))
            {
                sqlCmd.CommandType = CommandType.StoredProcedure;
                sqlCmd.Parameters.Add("@tblname", SqlDbType.NVarChar).Value = tblName;
                sqlCmd.Parameters.Add("@SupplierNumber", SqlDbType.NVarChar).Value = supplierNumber;
                sqlCmd.Parameters.Add("@Identifier", SqlDbType.UniqueIdentifier).Value = identifier;
                sqlCmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar).Value = transactionType;
                sqlCmd.Parameters.Add("@createdon", SqlDbType.DateTime).Value = DateTime.Now;
                sqlCmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = errorMessage;
                sqlCmd.ExecuteNonQuery(); 
            }
        }
       
    }
}
