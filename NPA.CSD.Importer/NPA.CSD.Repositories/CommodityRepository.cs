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
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class CommodityRepository : BaseRepository, ICommodityRepository
    {
        List<KeyValuePair<string, Guid>> existingCommodities = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedCommodities;

        List<KeyValuePair<string, Guid>> existingCommmodityClasses = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedCommmodityClasses;

        public CommodityRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Commodity Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.commodity.ToString();
                stats = new RepoStatistics(importType);

                existingCommodities = GetExistingCommodities();
                groupedCommodities = existingCommodities.ToLookup(c => c.Key, c => c.Value);

                existingCommmodityClasses = GetExistingCommodityClasses();
                groupedCommmodityClasses = existingCommmodityClasses.ToLookup(c => c.Key, c => c.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        public async Task ImportCommodities()
        {
            try
            {
                Trace.WriteLine("Fetching commodities from CSD Database");
                var csdCommmodities = csdDatabase.uspGetMDCommodity().ToList();
                stats.totalRecords = csdCommmodities.Count;
                Trace.WriteLine($"{stats.totalRecords} commodities retrieved");

                Trace.WriteLine($"Mapping to local Commodity objects");
                List<Objects.Commodity> commodities = MapStoredProcResultToCommodites(csdCommmodities);

                int total = commodities.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_commodity> crmCommodities = commodities.Select((c, index) => SetCommodity(c, index, total)).ToList();

                crmCommodities = crmCommodities.Where(c => c != null).ToList();
                
                stats.mappingSuccessCount = crmCommodities.Count;
                stats.excludedByDate = 0;

                Trace.WriteLine("Batching commodity inserts and updates");

                for (int i = 0; i < crmCommodities.Count; i++)
                {
                    if (i % 100 == 0)
                    {
                        Trace.WriteLine($"Commodities turned into batches: {i}");
                    }

                    var commodity = crmCommodities[i];

                    var existingCommoditiesById = CheckIfCommodityExists(commodity.nvi_commoditycode);

                    if (existingCommoditiesById.Count > 0)
                    {
                        UpdateExisting(commodity, existingCommoditiesById);
                    }
                    else
                    {
                        CreateNew(commodity);
                    }
                }
                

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

        private void UpdateExisting(nvi_commodity commodity, List<nvi_commodity> existingCommoditiesById)
        {
            foreach (var comm in existingCommoditiesById)
            {
                var existingId = comm.Id;

                var updateComm = commodity;
                updateComm.Id = existingId;
                updateComm.nvi_commodityId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateComm
                };

                updateRequests.Add(updateReq);
            }
        }

        private void CreateNew(nvi_commodity commodity)
        {
            var createReq = new CreateRequest
            {
                Target = commodity
            };

            createRequests.Add(createReq);
        }

        private List<Commodity> MapStoredProcResultToCommodites(List<uspGetMDCommodity_Result> csdCommmodities)
        {
            var commodities = new List<Commodity>();

            foreach (var inputRow in csdCommmodities)
            {
                try
                {
                    var comm = new Commodity
                    {
                        Name = inputRow.CommodityName,
                        ClassId = inputRow.ClassID,
                        CommodityId = inputRow.CommodityID,
                        EffectiveDate = string.IsNullOrEmpty(inputRow.EffectiveDate) ? new DateTime() : DateTime.Parse(inputRow.EffectiveDate),
                        //this is mixed around on the staging db
                        IsActive = string.IsNullOrEmpty(inputRow.IsActive) ? null : (bool?)(inputRow.IsActive == "1" ? true : false),
                        Code = inputRow.Code,
                    };

                    commodities.Add(comm);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return commodities;
        }

        private List<KeyValuePair<string, Guid>> GetExistingCommodities()
        {

            var commodityProcResults = crmDatabase.nvsp_GetExistingCommoditiesWithCodes().ToList();

            var commodities = commodityProcResults.Select(e => new KeyValuePair<string, Guid>(e.nvi_commoditycode, e.nvi_commodityid)).ToList();

            return commodities;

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

        public List<nvi_commodity> CheckIfCommodityExists(string CommodityId)
        {
            if (string.IsNullOrEmpty(CommodityId))
            {
                return new List<nvi_commodity>();
            }

            var matchingCommodities = groupedCommodities[CommodityId];

            var existingCommoditiesById = matchingCommodities.Select(m => new nvi_commodity() { Id = m, nvi_commodityId = m }).ToList();

            return existingCommoditiesById;
        }


        public EntityReference GetCommodityClassReferenceById(string CommodityClassId)
        {
            if (CommodityClassId == null)
            {
                return null;
            }

            var matchingCommodityClasses = groupedCommmodityClasses[CommodityClassId];

            var existingCommmodityClasses = matchingCommodityClasses.Select(s => new EntityReference(Account.EntityLogicalName, s)).ToList();

            var commodityClassRef = existingCommmodityClasses.FirstOrDefault();

            return commodityClassRef;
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

        public nvi_commodity SetCommodity(Objects.Commodity Commodity, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }
            try
            {
                nvi_commodity commodity = new nvi_commodity();

                commodity.nvi_commoditycode = Commodity.Code;
                commodity.nvi_effectivedate = Commodity.EffectiveDate;
                commodity.nvi_isactive = Commodity.IsActive;
                commodity.nvi_name = Commodity.Name;
                commodity.nvi_commodityclassid = Commodity.ClassId != null ? Commodity.ClassId.ToString() : null;

                if (Commodity.ClassId != null)
                {
                    commodity.nvi_mdclassId = GetCommodityClassReferenceById(Commodity.ClassId.ToString());
                }

                return commodity;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return null;
            }
        }
    }
}
