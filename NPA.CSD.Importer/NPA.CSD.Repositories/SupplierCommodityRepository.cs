

using System.Data.Entity.Core.Objects;
using NPA.CSD.RawConnector;

namespace NPA.CSD.Repositories
{
    using Microsoft.Xrm.Sdk;
    using Microsoft.Xrm.Sdk.Client;
    using Microsoft.Xrm.Sdk.Messages;
    using Microsoft.Xrm.Sdk.Query;
    using NPA.Bindings;
    using NPA.CSD.Connector;
    using NPA.CSD.Interfaces;
    using NPA.CSD.Objects;
    using NPA.CSD.Objects.Helper;
    using NPA.CSD.Utilities;
    using NPA.XRM.EF;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.Linq;
    using System.ServiceModel.Description;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Task = System.Threading.Tasks.Task;

    public class SupplierCommodityRepository : BaseRepository
    {
        List<KeyValuePair<int, Entity>> existingSupplierCommodityGroups = new List<KeyValuePair<int, Entity>>();
        ILookup<int, Entity> groupedSupplierCommodityGroups;
        List<KeyValuePair<string, Guid>> existingCommodities = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedCommodities;
        List<CommoditiesFlat_Result> commoditiesFlat = new List<CommoditiesFlat_Result>();

        List<SupplierWithCount> existingSupplierNumbers = new List<SupplierWithCount>();

        List<Task> overallThreads = new List<Task>();
        public List<CreateRequest> supplierCreateRequests = new List<CreateRequest>();
        public List<UpdateRequest> supplierUpdateRequests = new List<UpdateRequest>();

        bool flatten = false;

        public SupplierCommodityRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            stats = new RepoStatistics(ImportType.commoditygroupitem.ToString());
            try
            {
                Trace.WriteLine("Initializing Group Items Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;

                Trace.WriteLine($"Flatten enabled: {config.flatten}");

                existingSupplierNumbers = GetExistingSupplierWithSupplierNumbers();

                commoditiesFlat = GetFlattenedCommodities();

                existingCommodities = GetExistingCommodities();
                groupedCommodities = existingCommodities.ToLookup(c => c.Key, c => c.Value);

                existingSupplierCommodityGroups = GetExistingSupplierCommodityGroups();
                groupedSupplierCommodityGroups = existingSupplierCommodityGroups.ToLookup(a => a.Key, a => a.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }


        public List<SupplierWithCount> GetExistingSupplierWithSupplierNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSupplierForGroupItemsWithCount().ToList();

            Trace.WriteLine($"Suppliers targeted: {suppliersFromDb.Count}");

            return suppliersFromDb.Select(e => new SupplierWithCount{
                    SupplierNumber = e.new_CSDSupplierNr, 
                    AccountId = e.accountid,
                    ItemCount = e.itemCount ?? 0 
                }).ToList();
        }

        private List<CommoditiesFlat_Result> GetFlattenedCommodities()
        {
            var crmDb = crmDatabase;

            var flattenedList = crmDb.CommoditiesFlat().ToList();

            Trace.WriteLine($"Flattend commodities fetched: {flattenedList.Count}");

            return flattenedList;
        }

        private List<KeyValuePair<string, Guid>> GetExistingGroupItems()
        {
            var groupItemProcResults = crmDatabase.nvsp_GetExistingSupplierCommodities().ToList();

            var supplierCommodities = groupItemProcResults.Select(gi => new KeyValuePair<string, Guid>
            (key: gi.nvi_suppliercommoditygroupitemid,
            value: gi.nvi_commoditygroupitemid)).ToList();

            return supplierCommodities;


        }

        public async Task ImportGroupItems(int? startFrom, int? endAt)
        {

            int coresPerOverallBatch = int.Parse(ConfigurationManager.AppSettings["coresPerOverallBatch"]);

            int batchStart = 0;
            int batchEnd = existingSupplierNumbers.Count;

            if (endAt.HasValue)
            {
                if (endAt.Value < existingSupplierNumbers.Count)
                {
                    batchEnd = endAt.Value;
                }
            }

            if (startFrom.HasValue)
            {
                if (startFrom.Value > 0)
                {
                    batchStart = startFrom.Value;
                }
            }



            int batchSize = batchEnd - batchStart;

            Trace.WriteLine($"Starting overall batch {batchEnd}-{batchStart}");

            TimeSpan overallPeriod = TimeSpan.FromSeconds(10);
            int overallBatchesDone = 0;

            var overallRunner = new OverallBatchRunner(this,_config);

            for (int i = batchEnd -1 ; i >= batchStart; i--)
            {
                var supplierNumber = i;
                var supplier = existingSupplierNumbers[supplierNumber];

                Trace.WriteLine($"Starting overall batch {supplier.SupplierNumber}-{i}");

                overallThreads.Add(overallRunner.ExecuteBatch(supplier));

            }

            await System.Threading.Tasks.Task.WhenAll(overallThreads);
        }

        public async Task ImportGroupBySupplier(SupplierWithCount supplier)
        {
            try
            {
                List<RawConnector.uspGetMDSupplierCommodityGroupItemsBySupplierNumber_Result> csdSupplierGroupItemsBatch = new List<RawConnector.uspGetMDSupplierCommodityGroupItemsBySupplierNumber_Result>();

                List<nvsp_GetExistingCommodityGroupItemsBySupplierId_Result> crmSupplierGroupItems = new List<nvsp_GetExistingCommodityGroupItemsBySupplierId_Result>();
                ILookup<string, Guid> groupedCrmSupplierGroupItems;

                csdSupplierGroupItemsBatch = await GetCsdSupplierGroupItemsAsync(supplier);

                if (csdSupplierGroupItemsBatch.Count == 0)
                {
                    await SetSupplierProcessed(supplier.AccountId);

                }

                if (csdSupplierGroupItemsBatch.Count == supplier.ItemCount)
                {
                    await SetSupplierProcessed(supplier.AccountId);
                }

                crmSupplierGroupItems = await GetCrmSupplierGroupItems(supplier);
                groupedCrmSupplierGroupItems = crmSupplierGroupItems.Select(c => new KeyValuePair<string, Guid>(c.nvi_CommodityCodeIdPair, c.nvi_commoditygroupitemId)).ToList().ToLookup(c => c.Key, c => c.Value);




                int csdMapCount = 0;

                List<SupplierCommodityGroupItem> supplierGroupItems = await MapToLocalSupplier(csdSupplierGroupItemsBatch);

                int total = supplierGroupItems.Count;

                int crmMapCount = 0;

                List<nvi_commoditygroupitem> crmGroupItems = await MapToCrmEntities(supplierGroupItems);

                var createRequestsLocal = new List<CreateRequest>();
                var updateRequestsLocal = new List<UpdateRequest>();
                await DetermineOperation(groupedCrmSupplierGroupItems, crmGroupItems);

                

                stats.totalInserts = createRequests.Count;
                stats.totalUpdates = updateRequests.Count;

                var insertRunner = new InsertBatchRunner(service,_config,stats,supplier.SupplierNumber);
                await insertRunner.QueueBatches(supplierCreateRequests);
                await insertRunner.ProcessBatches();

                var updateRunner = new UpdateBatchRunner(service,_config,stats,supplier.SupplierNumber);
                await updateRunner.QueueBatches(supplierUpdateRequests);
                await updateRunner.ProcessBatches();
                    
                await SetSupplierProcessed(supplier.AccountId);
            }
            catch (Exception ex)
            {
                insertFailures.Add($"{ex.Message} - {ex.StackTrace}");
                throw;
            }

            WriteFailures($"{supplier.SupplierNumber}-overallBatch");
        }

        private async Task DetermineOperation(ILookup<string, Guid> groupedCrmSupplierGroupItems, List<nvi_commoditygroupitem> crmGroupItems)
        {
            await Task.Run(() =>
            {
                crmGroupItems.ForEach(groupItem =>
                {
                    string codeIdPair = groupItem["nvi_commoditycodeidpair"] != null ? (string)groupItem["nvi_commoditycodeidpair"] : groupItem.nvi_SupplierCommodityGroupID + groupItem.nvi_CommodityCode;

                    var existingGroupItems = groupedCrmSupplierGroupItems[codeIdPair];

                    if (existingGroupItems.Count() > 0)
                    {
                        var groupItemsAsEntities = existingGroupItems.Select(x => new nvi_commoditygroupitem()
                        {
                            Id = x
                        }).ToList();

                        UpdateExistingSupplierGroupItems(groupItem, groupItemsAsEntities);
                    }
                    else
                    {
                        CreateNewGroupItem(groupItem);
                    }

                });
            });

            
        }

        private async Task<List<nvi_commoditygroupitem>> MapToCrmEntities(List<SupplierCommodityGroupItem> supplierGroupItems)
        {
            return await Task.Run(() =>
            {
                List<nvi_commoditygroupitem> crmGroupItems = supplierGroupItems.Select((sgi) =>
                {
                    try
                    {
                        

                        nvi_commoditygroupitem commodityGroupItem = new nvi_commoditygroupitem();



                        EntityReference returnedCommodityGroup = !string.IsNullOrEmpty(sgi.CommodityGroupId) ?
                                                                    GetCommodityGroupUsingCommodityGroupId(sgi.CommodityGroupId) : new EntityReference();

                        EntityReference returnedSupplier = !string.IsNullOrEmpty(sgi.CommodityGroupId) ?
                                                                    GetSupplierUsingCommodityGroupId(sgi.CommodityGroupId) : new EntityReference();

                        commodityGroupItem.nvi_SupplierCommodityGroupItemID = sgi.SupplierCommodityGroupItemId;
                        commodityGroupItem.nvi_CommodityCode = sgi.CommodityCode;
                        commodityGroupItem.nvi_ItemCreatedDate = sgi.ItemCreatedDate;
                        commodityGroupItem.nvi_ItemEditDate = sgi.ItemEditDate;
                        commodityGroupItem.nvi_ItemLastDateModified = sgi.ItemLastDateModified;
                        commodityGroupItem.nvi_SupplierCommodityGroupID = sgi.CommodityGroupId;

                        if (flatten)
                        {
                            EntityReference returnedCommodity = !string.IsNullOrEmpty(sgi.CommodityCode) ?
                                                                                GetCommodityUsingCommodityCode(sgi.CommodityCode) : new EntityReference();

                            //Link item to Commodity
                            if (returnedCommodity != null && returnedCommodity.Id != Guid.Empty)
                            {
                                commodityGroupItem.nvi_CommodityId = returnedCommodity;

                                if (flatten)
                                {
                                    //update readonly commodity fields
                                    var flattenedCommodity = commoditiesFlat.FirstOrDefault(c => c.nvi_commodityId == returnedCommodity.Id);

                                    if (flattenedCommodity != null)
                                    {
                                        commodityGroupItem.nvi_SegmentId = new EntityReference(nvi_segment.EntityLogicalName, flattenedCommodity.nvi_segmentid);
                                        commodityGroupItem.nvi_FamilyId = new EntityReference(nvi_family.EntityLogicalName, flattenedCommodity.nvi_familyId);
                                        commodityGroupItem.nvi_ClassId = new EntityReference(nvi_class.EntityLogicalName, flattenedCommodity.nvi_classId);
                                        commodityGroupItem.nvi_CommodityId = new EntityReference(nvi_commodity.EntityLogicalName, flattenedCommodity.nvi_commodityId);
                                    }
                                }
                            }
                        }



                        //Link item to Commodity Group
                        if (returnedCommodityGroup != null && returnedCommodityGroup.Id != Guid.Empty)
                        {
                            commodityGroupItem.nvi_CommodityGroupId = returnedCommodityGroup;
                        }
                        //Link item to supplier
                        if (returnedSupplier != null && returnedSupplier.Id != Guid.Empty)
                        {
                            commodityGroupItem.nvi_SupplierId = returnedSupplier;
                        }

                        commodityGroupItem["nvi_commoditycodeidpair"] = sgi.CommodityCodeIdPair;

                        stats.mappingSuccessCount += 1;

                        return commodityGroupItem;
                    }
                    catch (Exception e)
                    {
                        mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                        return null;
                    }
                })
                                .Where(x => x != null)
                                .ToList();
                return crmGroupItems;
            });

            
        }

        private async Task<List<SupplierCommodityGroupItem>> MapToLocalSupplier(List<RawConnector.uspGetMDSupplierCommodityGroupItemsBySupplierNumber_Result> csdSupplierGroupItemsBatch)
        {
            return await Task.Run(() => { 
                var supplierGroupItems = csdSupplierGroupItemsBatch.Select((inputRow) =>
                {
                    
                    try
                    {
                        SupplierCommodityGroupItem groupItem = new SupplierCommodityGroupItem
                        {
                            CommodityCode = inputRow.CommodityCode,
                            CommodityId = inputRow.CommodityCode,
                            ItemCreatedDate = string.IsNullOrEmpty(inputRow.CreatedDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(inputRow.CreatedDate),
                            ItemEditDate = string.IsNullOrEmpty(inputRow.EditDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(inputRow.EditDate),
                            ItemLastDateModified = inputRow.LastDateModified,
                            CommodityGroupId = inputRow.CommodityGroupID
                        };

                        stats.mappingSuccessCount += 1;

                        return groupItem;
                    }
                    catch (Exception e)
                    {
                        mappingFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                        return null;
                    }
                })
                                .Where(x => x != null)
                                .ToList();
                return supplierGroupItems;
            });
            
        }

        private async Task<List<nvsp_GetExistingCommodityGroupItemsBySupplierId_Result>> GetCrmSupplierGroupItems(SupplierWithCount supplier)
        {
            return await Task.Run(() => {
                return crmDatabase.nvsp_GetExistingCommodityGroupItemsBySupplierId(supplier.AccountId).ToList();
            });
            
        }

        private async System.Threading.Tasks.Task<List<RawConnector.uspGetMDSupplierCommodityGroupItemsBySupplierNumber_Result>> GetCsdSupplierGroupItemsAsync(SupplierWithCount supplier)
        {
            return await System.Threading.Tasks.Task.Run(() =>
            {
                List<RawConnector.uspGetMDSupplierCommodityGroupItemsBySupplierNumber_Result> csdSupplierGroupItemsBatch;
                using (var rawCsdConnection = new CSDStgV2_SyncEntities())
                {
                    csdSupplierGroupItemsBatch = rawCsdConnection.uspGetMDSupplierCommodityGroupItemsBySupplierNumber(supplier.SupplierNumber).ToList();
                }

                return csdSupplierGroupItemsBatch;
            });

            
        }

        private async System.Threading.Tasks.Task SetSupplierProcessed(Guid AccountId)
        {
            await System.Threading.Tasks.Task.Run(() =>
            {
                var supplierUpdate = new Entity
                {
                    LogicalName = "account",
                    Id = AccountId,
                    Attributes =
                            {
                                { "nvi_groupitemsimported", true }
                            }
                };


                service.Update(supplierUpdate);
            });

            
        }

        public void ProcessBatchRequestsInSupplierThread(string supplierNumber, List<CreateRequest> createRequestsLocal, List<UpdateRequest> updateRequestsLocal)
        {
            DateTime insertStart = DateTime.Now;
            Trace.WriteLine("Processing Batches");

            batchSizeString = ConfigurationManager.AppSettings["crmBatchSize"];
            batchSize = string.IsNullOrEmpty(batchSizeString) ? 100 : int.Parse(batchSizeString);

            var insertEnabledSetting = ConfigurationManager.AppSettings["insertEnabled"];
            bool insertEnabled = string.IsNullOrEmpty(insertEnabledSetting) ? false : bool.Parse(insertEnabledSetting);

            Trace.WriteLine($"Insert On: {insertEnabled}");

            if (insertEnabled)
            {
                var insertBatches = createRequestsLocal.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

                var insertCount = createRequestsLocal.Count();

                var insertEntity = createRequestsLocal.FirstOrDefault();
                var tableName = insertEntity != null ? insertEntity.Target.LogicalName : "unknown";

                Trace.WriteLine($"{insertBatches.Count()} insert batches");

                int coresPerInsert = int.Parse(ConfigurationManager.AppSettings["coresPerInsert"]);

                var pOptions = new ParallelOptions()
                {
                    MaxDegreeOfParallelism = coresPerInsert
                };

                int batchCount = insertBatches.Count();

                Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerInsert }, (i) =>
                {
                    try
                    {
                        ConfigurationManager.RefreshSection("AppSettings");

                        var insertBatch = insertBatches.ElementAt(i);


                        Trace.WriteLine("Creating CRM Connection");
                        ClientCredentials clientCredentials = new ClientCredentials();
                        clientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CRMUsername"];
                        clientCredentials.UserName.Password = ConfigurationManager.AppSettings["CRMPassword"];

                        var orgEndPoint = new Uri(ConfigurationManager.AppSettings["CRMOrganisationEndPoint"]);

                        int crmParallelTimeout = int.Parse(ConfigurationManager.AppSettings["crmParallelTimeout"]);

                        using (
                        var orgProxy = new OrganizationServiceProxy(ServiceConfigurationFactory.CreateManagement<IOrganizationService>(orgEndPoint), clientCredentials)
                        {
                            Timeout = new TimeSpan(crmParallelTimeout, 0, 0)
                        })
                        {

                            orgProxy.EnableProxyTypes();


                            var insertMultipleRequest = new ExecuteMultipleRequest
                            {
                                Settings = new ExecuteMultipleSettings
                                {
                                    ContinueOnError = true,
                                    ReturnResponses = true
                                },
                                Requests = new OrganizationRequestCollection()
                            };

                            insertMultipleRequest.Requests.AddRange(insertBatch);

                            ExecuteMultipleResponse results = orgProxy.Execute(insertMultipleRequest) as ExecuteMultipleResponse;

                            results.Responses.ToList()
                                .Where(resp => resp.Fault != null)
                                .ToList()
                                .ForEach(resp =>
                                {
                                    var f = resp.Fault;
                                    var createReq = insertBatch.ElementAt(resp.RequestIndex);
                                    var entity = createReq.Target;
                                    var identifier = GetEntityIdentifier(entity);

                                    insertFailures.Add($"Insert Error - {entity.LogicalName} - {f.Timestamp} - Message:{f.Message}. ErrorCode:{f.ErrorCode}. Details:{f.ErrorDetails} InnerFault:{f.InnerFault} - Trace:{f.TraceText}");
                                    using (var csdDatabaseForThread = new CSDCRMAdapterEntities())
                                    {
                                        csdDatabaseForThread.uspSaveCSDImportError(entity.LogicalName, $"insert - {identifier}", f.Timestamp, f.Message, f.TraceText, f.ToString());
                                    }
                                });

                            Trace.WriteLine($"Insert batch {supplierNumber}-{i} completed");

                        }

                        WriteFailures($"{supplierNumber}-{i}-crmInsertErrors");

                        //insertBatch = null;
                    }
                    catch (Exception threadEx)
                    {
                        FailureNotification(importType, threadEx.Message, threadEx.StackTrace, threadEx.ToString());
                        Trace.WriteLine($"Thread {i} failed - {threadEx.Message}");
                    }


                });

                WriteInsertResult();

                Trace.WriteLine($"Insert batches complete. {insertFailures.Count} failures");
            }

            var updateEnabledSetting = ConfigurationManager.AppSettings["updateEnabled"];
            bool updateEnabled = string.IsNullOrEmpty(updateEnabledSetting) ? false : bool.Parse(updateEnabledSetting);


            Trace.WriteLine($"Update On: {updateEnabled}");

            if (updateEnabled)
            {
                var updateBatches = updateRequestsLocal.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

                Trace.WriteLine($"{updateBatches.Count()} update batches");
                DateTime updateStart = DateTime.Now;

                var updateCount = updateRequestsLocal.Count();

                var updateEntity = updateRequestsLocal.FirstOrDefault();
                var tableName = updateEntity != null ? updateEntity.Target.LogicalName : "unknown";

                //int updateBatchesCompleted = 0;

                int coresPerUpdate = int.Parse(ConfigurationManager.AppSettings["coresPerUpdate"]);

                int batchCount = updateBatches.Count();

                Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerUpdate }, (i) =>
                {
                    ConfigurationManager.RefreshSection("AppSettings");

                    var updateBatch = updateBatches.ElementAt(i);


                    Trace.WriteLine("Creating CRM Connection");
                    ClientCredentials clientCredentials = new ClientCredentials();
                    clientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CRMUsername"];
                    clientCredentials.UserName.Password = ConfigurationManager.AppSettings["CRMPassword"];

                    var orgEndPoint = new Uri(ConfigurationManager.AppSettings["CRMOrganisationEndPoint"]);

                    using (var orgProxy = new OrganizationServiceProxy(ServiceConfigurationFactory.CreateManagement<IOrganizationService>(orgEndPoint), clientCredentials)
                    {
                        Timeout = TimeSpan.FromMinutes(5)
                    })
                    {
                        orgProxy.EnableProxyTypes();

                        var updateMultipleRequest = new ExecuteMultipleRequest
                        {
                            Settings = new ExecuteMultipleSettings
                            {
                                ContinueOnError = true,
                                ReturnResponses = true
                            },
                            Requests = new OrganizationRequestCollection()
                        };

                        updateMultipleRequest.Requests.AddRange(updateBatch);

                        ExecuteMultipleResponse results = orgProxy.Execute(updateMultipleRequest) as ExecuteMultipleResponse;

                        results.Responses.ToList()
                            .Where(resp => resp.Fault != null)
                            .ToList()
                            .ForEach(resp =>
                            {
                                var f = resp.Fault;
                                var createReq = updateBatch.ElementAt(resp.RequestIndex);
                                var entity = createReq.Target;
                                var identifier = GetEntityIdentifier(entity);

                                insertFailures.Add($"Update Error - {entity.LogicalName} - {f.Timestamp} - Message:{f.Message}. ErrorCode:{f.ErrorCode}. Details:{f.ErrorDetails} InnerFault:{f.InnerFault} - Trace:{f.TraceText}");

                                using (var csdDatabaseForThread = new CSDCRMAdapterEntities())
                                {
                                    csdDatabaseForThread.uspSaveCSDImportError(entity.LogicalName, $"update - {identifier}", f.Timestamp, f.Message, f.TraceText, f.ToString());
                                }
                            });

                        Trace.WriteLine($"Update batch {supplierNumber}-{i} completed");

                    }

                    WriteFailures($"{supplierNumber}-{i}-crmUpdateErrors");
                    updateBatch = null;
                });
                WriteUpdateResult();

                Trace.WriteLine($"Update batches complete. {insertFailures.Count} failures");
            }
        }

        public void ProcessBatchRequestsInThread(int offSet, List<CreateRequest> createRequestsLocal, List<UpdateRequest> updateRequestsLocal)
        {
            DateTime insertStart = DateTime.Now;
            Trace.WriteLine("Processing Batches");

            var batchSizeString = ConfigurationManager.AppSettings["crmBatchSize"];
            var batchSize = string.IsNullOrEmpty(batchSizeString) ? 100 : int.Parse(batchSizeString);

            var insertEnabledSetting = ConfigurationManager.AppSettings["insertEnabled"];
            bool insertEnabled = string.IsNullOrEmpty(insertEnabledSetting) ? false : bool.Parse(insertEnabledSetting);

            Trace.WriteLine($"Insert On: {insertEnabled}");

            if (insertEnabled)
            {
                var insertBatches = createRequestsLocal.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

                var insertCount = createRequestsLocal.Count();

                var insertEntity = createRequestsLocal.FirstOrDefault();
                var tableName = insertEntity != null ? insertEntity.Target.LogicalName : "unknown";

                Trace.WriteLine($"{insertBatches.Count()} insert batches");

                int coresPerInsert = int.Parse(ConfigurationManager.AppSettings["coresPerInsert"]);

                var pOptions = new ParallelOptions()
                {
                    MaxDegreeOfParallelism = coresPerInsert
                };

                int batchCount = insertBatches.Count();

                Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerInsert }, (i) =>
                {
                    try
                    {
                        ConfigurationManager.RefreshSection("AppSettings");

                        var insertBatch = insertBatches.ElementAt(i);


                        Trace.WriteLine("Creating CRM Connection");
                        ClientCredentials clientCredentials = new ClientCredentials();
                        clientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CRMUsername"];
                        clientCredentials.UserName.Password = ConfigurationManager.AppSettings["CRMPassword"];

                        var orgEndPoint = new Uri(ConfigurationManager.AppSettings["CRMOrganisationEndPoint"]);

                        int crmParallelTimeout = int.Parse(ConfigurationManager.AppSettings["crmParallelTimeout"]);

                        using (
                        var orgProxy = new OrganizationServiceProxy(ServiceConfigurationFactory.CreateManagement<IOrganizationService>(orgEndPoint), clientCredentials)
                        {
                            Timeout = new TimeSpan(crmParallelTimeout, 0, 0)
                        })
                        {

                            orgProxy.EnableProxyTypes();


                            var insertMultipleRequest = new ExecuteMultipleRequest
                            {
                                Settings = new ExecuteMultipleSettings
                                {
                                    ContinueOnError = true,
                                    ReturnResponses = true
                                },
                                Requests = new OrganizationRequestCollection()
                            };

                            insertMultipleRequest.Requests.AddRange(insertBatch);

                            ExecuteMultipleResponse results = orgProxy.Execute(insertMultipleRequest) as ExecuteMultipleResponse;

                            results.Responses.ToList()
                                .Where(resp => resp.Fault != null)
                                .ToList()
                                .ForEach(resp =>
                                {
                                    var f = resp.Fault;
                                    var createReq = insertBatch.ElementAt(resp.RequestIndex);
                                    var entity = createReq.Target;
                                    var identifier = GetEntityIdentifier(entity);

                                    insertFailures.Add($"Insert Error - {entity.LogicalName} - {f.Timestamp} - Message:{f.Message}. ErrorCode:{f.ErrorCode}. Details:{f.ErrorDetails} InnerFault:{f.InnerFault} - Trace:{f.TraceText}");
                                    using (var csdDatabaseForThread = new CSDCRMAdapterEntities())
                                    {
                                        csdDatabaseForThread.uspSaveCSDImportError(entity.LogicalName, $"insert - {identifier}", f.Timestamp, f.Message, f.TraceText, f.ToString());
                                    }
                                });

                            Trace.WriteLine($"Insert batch {i} completed");

                        }

                        WriteFailures($"{offSet}-{i}-crmInsertErrors");

                        //insertBatch = null;
                    }
                    catch (Exception threadEx)
                    {
                        FailureNotification(importType, threadEx.Message, threadEx.StackTrace, threadEx.ToString());
                        Trace.WriteLine($"Thread {i} failed - {threadEx.Message}");
                    }


                });






                Trace.WriteLine($"Insert batches complete. {insertFailures.Count} failures");
            }

            var updateEnabledSetting = ConfigurationManager.AppSettings["updateEnabled"];
            bool updateEnabled = string.IsNullOrEmpty(updateEnabledSetting) ? false : bool.Parse(updateEnabledSetting);


            Trace.WriteLine($"Update On: {insertEnabled}");

            if (updateEnabled)
            {
                var updateBatches = updateRequestsLocal.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

                Trace.WriteLine($"{updateBatches.Count()} update batches");
                DateTime updateStart = DateTime.Now;

                var updateCount = updateRequestsLocal.Count();

                var updateEntity = updateRequestsLocal.FirstOrDefault();
                var tableName = updateEntity != null ? updateEntity.Target.LogicalName : "unknown";

                //int updateBatchesCompleted = 0;

                int coresPerUpdate = int.Parse(ConfigurationManager.AppSettings["coresPerUpdate"]);

                int batchCount = updateBatches.Count();

                Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerUpdate }, (i) =>
                {
                    ConfigurationManager.RefreshSection("AppSettings");

                    var updateBatch = updateBatches.ElementAt(i);


                    Trace.WriteLine("Creating CRM Connection");
                    ClientCredentials clientCredentials = new ClientCredentials();
                    clientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CRMUsername"];
                    clientCredentials.UserName.Password = ConfigurationManager.AppSettings["CRMPassword"];

                    var orgEndPoint = new Uri(ConfigurationManager.AppSettings["CRMOrganisationEndPoint"]);

                    using (var orgProxy = new OrganizationServiceProxy(ServiceConfigurationFactory.CreateManagement<IOrganizationService>(orgEndPoint), clientCredentials)
                    {
                        Timeout = TimeSpan.FromMinutes(5)
                    })
                    {
                        orgProxy.EnableProxyTypes();

                        var updateMultipleRequest = new ExecuteMultipleRequest
                        {
                            Settings = new ExecuteMultipleSettings
                            {
                                ContinueOnError = true,
                                ReturnResponses = true
                            },
                            Requests = new OrganizationRequestCollection()
                        };

                        updateMultipleRequest.Requests.AddRange(updateBatch);

                        ExecuteMultipleResponse results = orgProxy.Execute(updateMultipleRequest) as ExecuteMultipleResponse;

                        results.Responses.ToList()
                            .Where(resp => resp.Fault != null)
                            .ToList()
                            .ForEach(resp =>
                            {
                                var f = resp.Fault;
                                var createReq = updateBatch.ElementAt(resp.RequestIndex);
                                var entity = createReq.Target;
                                var identifier = GetEntityIdentifier(entity);

                                insertFailures.Add($"Update Error - {entity.LogicalName} - {f.Timestamp} - Message:{f.Message}. ErrorCode:{f.ErrorCode}. Details:{f.ErrorDetails} InnerFault:{f.InnerFault} - Trace:{f.TraceText}");

                                using (var csdDatabaseForThread = new CSDCRMAdapterEntities())
                                {
                                    csdDatabaseForThread.uspSaveCSDImportError(entity.LogicalName, $"update - {identifier}", f.Timestamp, f.Message, f.TraceText, f.ToString());
                                }
                            });

                        Trace.WriteLine($"Update batch {i} completed");

                    }

                    WriteFailures($"{offSet}-{i}-crmUpdateErrors");
                    updateBatch = null;
                });

                Trace.WriteLine($"Update batches complete. {insertFailures.Count} failures");
            }
        }


        private List<SupplierCommodityGroupItem> MapStoredProcResultsToGroupItems(List<uspGetMDSupplierCommodityGroupItems_Result> csdGroupItems)
        {
            var supplierGroupItems = new List<SupplierCommodityGroupItem>();

            foreach (var inputRow in csdGroupItems)
            {
                try
                {
                    SupplierCommodityGroupItem groupItem = new SupplierCommodityGroupItem
                    {
                        CommodityCode = inputRow.CommodityCode,
                        CommodityGroupItemId = inputRow.SupplierCommodityItemID.ToString(),
                        CommodityId = inputRow.CommodityCode,
                        ItemCreatedDate = string.IsNullOrEmpty(inputRow.CreatedDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(inputRow.CreatedDate),
                        ItemEditDate = string.IsNullOrEmpty(inputRow.EditDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(inputRow.EditDate),
                        ItemLastDateModified = inputRow.LastDateModified,
                        SupplierCommodityGroupItemId = inputRow.SupplierCommodityItemID.ToString(),
                        CommodityGroupId = inputRow.CommodityGroupID
                    };

                    supplierGroupItems.Add(groupItem);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return supplierGroupItems;
        }

        private List<SupplierCommodityGroupItem> MapStoredProcResultsToGroupItemsFromBatch(List<uspGetMDSupplierCommodityGroupItemsByRank_Result> csdGroupItems)
        {
            var supplierGroupItems = new List<SupplierCommodityGroupItem>();

            foreach (var inputRow in csdGroupItems)
            {
                try
                {
                    SupplierCommodityGroupItem groupItem = new SupplierCommodityGroupItem
                    {
                        CommodityCode = inputRow.CommodityCode,
                        CommodityGroupItemId = inputRow.SupplierCommodityItemID.ToString(),
                        CommodityId = inputRow.CommodityCode,
                        ItemCreatedDate = string.IsNullOrEmpty(inputRow.CreatedDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(inputRow.CreatedDate),
                        ItemEditDate = string.IsNullOrEmpty(inputRow.EditDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(inputRow.EditDate),
                        ItemLastDateModified = inputRow.LastDateModified,
                        SupplierCommodityGroupItemId = inputRow.SupplierCommodityItemID.ToString(),
                        CommodityGroupId = inputRow.CommodityGroupID
                    };

                    supplierGroupItems.Add(groupItem);
                }
                catch (Exception e)
                {
                    insertFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return supplierGroupItems;
        }


        private List<KeyValuePair<int, Entity>> GetExistingSupplierCommodityGroups()
        {
            Trace.WriteLine("Getting existing supplier commodity groups");

            var commGroups = crmDatabase.nvsp_GetExistingCommodityGroups().ToList();

            Trace.WriteLine($"Commodity Groups extracted: {commGroups.Count}");

            var crmRefs = commGroups
                .AsParallel()
                .Select(cg =>
                {
                    var valuePair = new KeyValuePair<int, Entity>(
                       key: cg.nvi_commoditygroupid.Value,
                       value: new Entity(nvi_commoditygroups.EntityLogicalName)
                       {
                           Attributes =
                             {
                                 { "nvi_commoditygroupsId" , cg.nvi_commoditygroupsId },
                                 { "nvi_supplierid", new EntityReference("account", cg.nvi_supplierid.Value)}
                             }
                       });

                    return valuePair;
                }).ToList();

            Trace.WriteLine($"Commodity Groups cached: {crmRefs.Count}");

            return crmRefs;

        }

        private List<KeyValuePair<string, Guid>> GetExistingCommodities()
        {
            var commodityProcResults = crmDatabase.nvsp_GetExistingCommoditiesWithCodes().ToList();

            var commodities = commodityProcResults.Select(e => new KeyValuePair<string, Guid>(e.nvi_commoditycode, e.nvi_commodityid)).ToList();

            return commodities;

        }

        public List<nvi_commoditygroupitem> CheckIfSupplierCommodityGroupItemExistInCrm(ILookup<string, Guid> latestGroupedCommodityGroupItems, string commodityGroupItemID)
        {
            if (string.IsNullOrEmpty(commodityGroupItemID))
            {
                return new List<nvi_commoditygroupitem>();
            }

            var matchingCommodyGroupItems = latestGroupedCommodityGroupItems[commodityGroupItemID];

            var existingCommodyGroupItemsById = matchingCommodyGroupItems.Select(m => new nvi_commoditygroupitem() { Id = m, nvi_commoditygroupitemId = m }).ToList();

            return existingCommodyGroupItemsById;
        }

        public nvi_commoditygroupitem SetSupplierCommodityGroupItem(SupplierCommodityGroupItem SupplierCommodityGroupItem, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }

            try
            {
                nvi_commoditygroupitem commodityGroupItem = new nvi_commoditygroupitem();



                EntityReference returnedCommodityGroup = !string.IsNullOrEmpty(SupplierCommodityGroupItem.CommodityGroupId) ?
                                                            GetCommodityGroupUsingCommodityGroupId(SupplierCommodityGroupItem.CommodityGroupId) : new EntityReference();

                EntityReference returnedSupplier = !string.IsNullOrEmpty(SupplierCommodityGroupItem.CommodityGroupId) ?
                                                            GetSupplierUsingCommodityGroupId(SupplierCommodityGroupItem.CommodityGroupId) : new EntityReference();

                commodityGroupItem["nvi_suppliercommoditygroupitemid"] = SupplierCommodityGroupItem.SupplierCommodityGroupItemId;
                commodityGroupItem["nvi_commoditycode"] = SupplierCommodityGroupItem.CommodityCode;
                commodityGroupItem["nvi_itemcreateddate"] = SupplierCommodityGroupItem.ItemCreatedDate;
                commodityGroupItem["nvi_itemeditdate"] = SupplierCommodityGroupItem.ItemEditDate;
                commodityGroupItem["nvi_itemlastdatemodified"] = SupplierCommodityGroupItem.ItemLastDateModified;
                commodityGroupItem["nvi_suppliercommoditygroupid"] = SupplierCommodityGroupItem.CommodityGroupId;

                if (flatten)
                {
                    EntityReference returnedCommodity = !string.IsNullOrEmpty(SupplierCommodityGroupItem.CommodityCode) ?
                                                                        GetCommodityUsingCommodityCode(SupplierCommodityGroupItem.CommodityCode) : new EntityReference();

                    //Link item to Commodity
                    if (returnedCommodity != null && returnedCommodity.Id != Guid.Empty)
                    {
                        commodityGroupItem.nvi_CommodityId = returnedCommodity;

                        if (flatten)
                        {
                            //update readonly commodity fields
                            var flattenedCommodity = commoditiesFlat.FirstOrDefault(c => c.nvi_commodityId == returnedCommodity.Id);

                            if (flattenedCommodity != null)
                            {
                                commodityGroupItem["nvi_segmentid"] = new EntityReference(nvi_segment.EntityLogicalName, flattenedCommodity.nvi_segmentid);
                                commodityGroupItem["nvi_familyid"] = new EntityReference(nvi_family.EntityLogicalName, flattenedCommodity.nvi_familyId);
                                commodityGroupItem["nvi_classid"] = new EntityReference(nvi_class.EntityLogicalName, flattenedCommodity.nvi_classId);
                                commodityGroupItem["nvi_commodityid"] = new EntityReference(nvi_commodity.EntityLogicalName, flattenedCommodity.nvi_commodityId);
                            }
                        }
                    }
                }



                //Link item to Commodity Group
                if (returnedCommodityGroup != null && returnedCommodityGroup.Id != Guid.Empty)
                {
                    commodityGroupItem["nvi_commoditygroupid"] = returnedCommodityGroup;
                }
                //Link item to supplier
                if (returnedSupplier != null && returnedSupplier.Id != Guid.Empty)
                {
                    commodityGroupItem["nvi_supplierid"] = returnedSupplier;
                }

                return commodityGroupItem;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return null;
            }
        }

        private EntityReference GetSupplierUsingCommodityGroupId(string commodityGroupId)
        {
            if (string.IsNullOrEmpty(commodityGroupId))
            {
                return null;
            }

            int commodityGroupIdString = int.Parse(commodityGroupId);

            var matchingSupplierGroups = groupedSupplierCommodityGroups[commodityGroupIdString];

            var existingSupplierGroupsById = matchingSupplierGroups.ToList();

            if (existingSupplierGroupsById.Count > 0)
            {
                var supplierRef = existingSupplierGroupsById.FirstOrDefault().GetAttributeValue<EntityReference>("nvi_supplierid");

                return supplierRef;
            }
            else
            {
                return null;
            }
        }

        public EntityReference GetCommodityUsingCommodityCode(string commodityCode)
        {
            if (string.IsNullOrEmpty(commodityCode))
            {
                return null;
            }

            var matchingCommodities = groupedCommodities[commodityCode];

            var existingCommoditiesById = matchingCommodities.Select(m => new nvi_commodity() { Id = m, nvi_commodityId = m }).ToList();

            if (existingCommoditiesById.Count > 0)
            {
                var commodityRef = existingCommoditiesById.FirstOrDefault().ToEntityReference();

                return commodityRef;
            }
            else
            {
                return null;
            }

        }

        public EntityReference GetCommodityGroupUsingCommodityGroupId(string commodityGroupId)
        {
            if (string.IsNullOrEmpty(commodityGroupId))
            {
                return null;
            }

            int commodityGroupIdString = int.Parse(commodityGroupId);

            var matchingSupplierGroups = groupedSupplierCommodityGroups[commodityGroupIdString];

            var existingSupplierGroupsById = matchingSupplierGroups.ToList();

            if (existingSupplierGroupsById.Count > 0)
            {
                var supplierGroupRef = existingSupplierGroupsById.FirstOrDefault().ToEntityReference();

                return supplierGroupRef;
            }
            else
            {
                return null;
            }


        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            EntityReference entityresults = new EntityReference();
            QueryExpression query = new QueryExpression("account");
            query.ColumnSet = new ColumnSet("nvi_uniqueregistrationreferencenumber");
            query.Criteria.AddCondition("nvi_uniqueregistrationreferencenumber", ConditionOperator.Equal, uniqueRegistrationReferenceNumber);

            EntityCollection results = service.RetrieveMultiple(query);

            return entityresults = results != null && results.Entities.Count > 0 ? results.Entities[0].ToEntityReference() : null;
        }

        public EntityReference GetAssociatedProvinceInfo(string provincecode)
        {
            QueryExpression qry = new QueryExpression("new_provinces");
            ColumnSet columns = new ColumnSet(true);
            qry.Criteria.AddCondition(new ConditionExpression("nvi_code", ConditionOperator.Equal, provincecode));

            EntityCollection results = service.RetrieveMultiple(qry);

            return results != null && results.Entities.Count > 0 ? results.Entities[0].ToEntityReference() : new EntityReference();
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

        public void MapCommodityCollectionEntitiesToCommodityGroup(List<nvi_commodity> commodities, nvi_commoditygroupitem suppliercommoditygroup)
        {
            // Create an ExecuteMultipleRequest object.
            ExecuteMultipleRequest requestWithResults = CommodityBatchingRequest();

            if (commodities != null && commodities.Count > 0)
            {
                foreach (nvi_commodity commodity in commodities)
                {
                    commodity.nvi_commoditygroupId = suppliercommoditygroup.ToEntityReference();

                    UpdateRequest updateCommodityRequest = new UpdateRequest()
                    {
                        Target = commodity,

                    };
                    requestWithResults.Requests.Add(updateCommodityRequest);
                }
                // Execute all the requests in the request collection using a single web method call.
                ExecuteMultipleResponse responseWithResults =
                    (ExecuteMultipleResponse)service.Execute(requestWithResults);
            }

        }

        private static ExecuteMultipleRequest CommodityBatchingRequest()
        {
            var requestWithResults = new ExecuteMultipleRequest()
            {
                // Assign settings that define execution behavior: continue on error, return responses. 
                Settings = new ExecuteMultipleSettings()
                {
                    ContinueOnError = true,
                    ReturnResponses = true
                },
                // Create an empty organization request collection.
                Requests = new OrganizationRequestCollection()
            };
            return requestWithResults;
        }

        public void CreateNewGroupItem(nvi_commoditygroupitem commodityGroupItem)
        {
            var createReq = new CreateRequest
            {
                Target = commodityGroupItem
            };

            supplierCreateRequests.Add(createReq);
        }

        public void CreateNewGroupItemInThread(List<CreateRequest> createRequestsLocal, nvi_commoditygroupitem commodityGroupItem)
        {
            var createReq = new CreateRequest
            {
                Target = commodityGroupItem
            };

            createRequestsLocal.Add(createReq);
        }

        public void UpdateExistingSupplierGroupItems(nvi_commoditygroupitem supplierCommodityGroupItem, List<nvi_commoditygroupitem> supplierGroupItemExists)
        {
            foreach (nvi_commoditygroupitem commoditysuppliergroupentity in supplierGroupItemExists)
            {
                var existingId = commoditysuppliergroupentity.Id;

                var updateCommoditygroupitem = supplierCommodityGroupItem;
                updateCommoditygroupitem.Id = existingId;
                updateCommoditygroupitem.nvi_commoditygroupitemId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateCommoditygroupitem
                };

                supplierUpdateRequests.Add(updateReq);
            }
        }

        public static void UpdateExistingSupplierGroupItemsInThread(List<UpdateRequest> updateRequestsLocal, nvi_commoditygroupitem supplierCommodityGroupItem, List<nvi_commoditygroupitem> supplierGroupItemExists)
        {
            foreach (nvi_commoditygroupitem commoditysuppliergroupentity in supplierGroupItemExists)
            {
                var existingId = commoditysuppliergroupentity.Id;

                var updateCommoditygroupitem = supplierCommodityGroupItem;
                updateCommoditygroupitem.Id = existingId;
                updateCommoditygroupitem.nvi_commoditygroupitemId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateCommoditygroupitem
                };

                updateRequestsLocal.Add(updateReq);
            }
        }



    }
}
