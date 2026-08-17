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
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Client;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using NPA.XRM.EF;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class SupplierCommodityGroupRepository : BaseRepository, ISupplierCommodityGroupRepository
    {
        List<KeyValuePair<int, Guid>> existingSupplierCommodityGroups = new List<KeyValuePair<int, Guid>>();
        ILookup<int, Guid> groupedSupplierCommodityGroups;
        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;
        List<KeyValuePair<string, Guid>> existingCommodities = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedCommodities;
        
        public List<UpdateRequest> accountUpdateRequests = new List<UpdateRequest>();


        public SupplierCommodityGroupRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
        
            try
            {
                Trace.WriteLine("Initializing Supplier Commodity Group Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.suppliercommoditygroup.ToString();
                stats = new RepoStatistics(importType);

                SetDateConfig();

                existingSupplierCommodityGroups = GetExistingSupplierCommodityGroups();
                groupedSupplierCommodityGroups = existingSupplierCommodityGroups.ToLookup(a => a.Key, a => a.Value);

                existingCommodities = GetExistingCommodities();
                groupedCommodities = existingCommodities.ToLookup(c => c.Key, c => c.Value);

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
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_commoditygroupdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_commoditygroupstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_commoditygroupdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_commoditygroupenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<nvi_commoditygroups> FilterByDates(List<nvi_commoditygroups> crmSupplierCommodityGroups)
        {
            crmSupplierCommodityGroups =  crmSupplierCommodityGroups
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmSupplierCommodityGroups.Count} using dates");

            return crmSupplierCommodityGroups;
        }

        public async Task ImportSupplierCommodityGroups()
        {
            try
            {
                Trace.WriteLine("Fetching Supplier Commodity Groups from CSD Database");
                var csdStart = DateTime.Now;
                var csdSupplierCommodityGroups = csdDatabase.uspGetMDSupplierCommodityGroup().ToList();
                stats.totalRecords = csdSupplierCommodityGroups.Count;
                var csdEnd = DateTime.Now;
                Trace.WriteLine($"{ stats.totalRecords} Supplier Commodity Groups retrieved in {csdEnd - csdStart}");

                Trace.WriteLine($"Mapping to local Supplier Commodity Group objects");
                List<Objects.SupplierCommodity> supplierCommodityGroups = MapStoredProcResultsToSupplierCommodities(csdSupplierCommodityGroups);

                int total = supplierCommodityGroups.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_commoditygroups> crmSupplierCommodityGroups = supplierCommodityGroups.AsParallel().Select(s => SetSupplierCommodityGroup(s)).ToList();

                crmSupplierCommodityGroups = crmSupplierCommodityGroups.Where(c => c != null).ToList();

                stats.mappingSuccessCount = crmSupplierCommodityGroups.Count;

                Trace.WriteLine($"{stats.mappingSuccessCount} mapped successfully");

                crmSupplierCommodityGroups = FilterByDates(crmSupplierCommodityGroups);

                stats.excludedByDate = stats.mappingSuccessCount - crmSupplierCommodityGroups.Count;

                Trace.WriteLine($"{stats.excludedByDate} excluded by dates");


                crmSupplierCommodityGroups.ForEach(supplierCommodity =>
                {
                    var existingSupplierCommoditiesById = CheckIfSupplierCommodityGroupExistInCrm(supplierCommodity.nvi_CommodityGroupID);

                    if (existingSupplierCommoditiesById.Count > 0)
                    {
                        UpdateExisting(supplierCommodity, existingSupplierCommoditiesById);
                    }
                    else
                    {
                        CreateNew(supplierCommodity);
                    }


                });

                Trace.WriteLine("Determining suppliers affected");
                FlagAccountsForGroupItemsImport(crmSupplierCommodityGroups);

                Trace.WriteLine($"{accountUpdateRequests.Count} supplier affected");

                stats.totalInserts = createRequests.Count;
                stats.totalUpdates = updateRequests.Count;

                Trace.WriteLine($"{stats.totalUpdates} updates");
                Trace.WriteLine($"{stats.totalInserts} creations");

                //don't update suppliers if all time selected
                if (startDate != new DateTime())
                {
                    Trace.WriteLine($"Marking suppliers for group items");
                    var accountUpdateReqRunner = new UpdateBatchRunner(service, _config, stats,null,true);
                    await accountUpdateReqRunner.QueueBatches(accountUpdateRequests);
                    await accountUpdateReqRunner.ProcessBatches();
                }                

                Trace.WriteLine($"Running insert batches");
                var insertRunner = new InsertBatchRunner(service, _config, stats);
                await insertRunner.QueueBatches(createRequests);
                await insertRunner.ProcessBatches();

                Trace.WriteLine($"Running update batches");
                var updateRunner = new UpdateBatchRunner(service, _config, stats);
                await updateRunner.QueueBatches(updateRequests);
                await updateRunner.ProcessBatches();

            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private void FlagAccountsForGroupItemsImport(List<nvi_commoditygroups> crmSupplierCommodityGroups)
        {
            var accUpdates = crmSupplierCommodityGroups
                .Where(cg => cg.nvi_supplierId != null)
                .Select(cg => cg.nvi_supplierId)
                .Distinct()
                .Select(s => new UpdateRequest
                {
                    Target = new Entity()
                    {
                        LogicalName = s.LogicalName,
                        Id = s.Id,
                        Attributes =
                            {
                                { "nvi_groupitemsimported", false }
                            }
                    }
                }).ToList();

            accountUpdateRequests.AddRange(accUpdates);
        }

        public void ProcessAccountUpdateRequests()
        {
            DateTime insertStart = DateTime.Now;
            Trace.WriteLine("Processing Account Batches");

            WriteMappingResult(importType);

            batchSizeString = ConfigurationManager.AppSettings["crmBatchSize"];
            batchSize = string.IsNullOrEmpty(batchSizeString) ? 100 : int.Parse(batchSizeString);

            ConfigurationManager.RefreshSection("AppSettings");

            var accountUpdateBatches = accountUpdateRequests.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

            Trace.WriteLine($"{accountUpdateBatches.Count()} account update batches");
            DateTime updateStart = DateTime.Now;

            var updateCount = accountUpdateRequests.Count();

            var updateEntity = accountUpdateRequests.FirstOrDefault();
            var tableName = updateEntity != null ? updateEntity.Target.LogicalName : "unknown";

            int coresPerUpdate = int.Parse(ConfigurationManager.AppSettings["coresPerUpdate"]);

            var batchCount = accountUpdateBatches.Count();

            int updateBatchesProcessed = 0;
            TimeSpan reportPeriod = TimeSpan.FromMinutes(0.1);

            using (new Timer(_ => {
                    
                Trace.WriteLine($"{DateTime.Now}: Account Updates processed = {updateBatchesProcessed}/{batchCount}");
                }, null, reportPeriod, reportPeriod))
            {

                Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerUpdate }, (i) =>
                {

                    var updateBatch = accountUpdateBatches.ElementAt(i);


                        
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

                                updateFailures.Add($"Update Error - {entity.LogicalName} - {f.Timestamp} - Message:{f.Message}. ErrorCode:{f.ErrorCode}. Details:{f.ErrorDetails} InnerFault:{f.InnerFault} - Trace:{f.TraceText}");

                                csdDatabase.uspSaveCSDImportError(entity.LogicalName, $"update - {identifier}", f.Timestamp, f.Message, f.TraceText, f.ToString());
                            });



                        //Trace.WriteLine($"Update batch {i} completed");
                    }


                    WriteUpdateResult();
                    WriteFailures("crmUpdate");

                    Interlocked.Increment(ref updateBatchesProcessed);
                });
            }

            Trace.WriteLine($"Account Update batches complete. {updateFailures.Count} failures");
            
        }


        private void CreateNew(nvi_commoditygroups supplierCommodity)
        {
            var createReq = new CreateRequest()
            {
                Target = supplierCommodity
            };

            createRequests.Add(createReq);
        }

        private void UpdateExisting(nvi_commoditygroups supplierCommodity, List<nvi_commoditygroups> existingSupplierCommoditiesById)
        {
            foreach (var supCom in existingSupplierCommoditiesById)
            {
                var existingId = supCom.Id;

                var updateSupCom = new nvi_commoditygroups();
                updateSupCom = supplierCommodity;
                updateSupCom.Id = existingId;
                updateSupCom.nvi_commoditygroupsId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateSupCom
                };

                updateRequests.Add(updateReq);
            }
        }

        private void SetAccountFlag(nvi_commoditygroups supplierCommodity)
        {
            if (supplierCommodity.nvi_supplierId != null)
            {
                if (supplierCommodity.nvi_supplierId.Id != Guid.Empty)
                {
                    var accountUpdate = new Entity()
                    {
                        LogicalName = supplierCommodity.nvi_supplierId.LogicalName,
                        Id = supplierCommodity.nvi_supplierId.Id,
                        Attributes =
                        {
                            { "nvi_groupitemsimported", false }
                        }
                    };

                    var updateAcc = new UpdateRequest
                    {
                        Target = accountUpdate
                    };

                    if (!accountUpdateRequests.Any(x => x.Target.Id == supplierCommodity.nvi_supplierId.Id))
                    {
                        accountUpdateRequests.Add(updateAcc);  
                    }

                    
                }
            }
        }

        private List<SupplierCommodity> MapStoredProcResultsToSupplierCommodities(List<uspGetMDSupplierCommodityGroup_Result> csdSupplierCommodityGroups)
        {
            var supplierCommodities = new List<SupplierCommodity>();

            foreach (var inputRow in csdSupplierCommodityGroups)
            {
                try
                {
                    SupplierCommodity supplierCommodity = new SupplierCommodity
                    {
                        CommodityGroupId = inputRow.CommodityGroupID,
                        CreatedDate = string.IsNullOrEmpty(inputRow.CreatedDate) ? (DateTime?)null : DateTime.Parse(inputRow.CreatedDate),
                        EditDate = string.IsNullOrEmpty(inputRow.EditDate) ? (DateTime?)null : DateTime.Parse(inputRow.EditDate),
                        IsActive = string.IsNullOrEmpty(inputRow.IsActive) ? false : (inputRow.IsActive.Equals("1") || inputRow.IsActive.Equals("true")),
                        LastDateModified = inputRow.LastDateModified,
                        Name = inputRow.Name,
                        NationWide = string.IsNullOrEmpty(inputRow.NationWide) ? false : (inputRow.NationWide.Equals("1") || inputRow.NationWide.Equals("true")),
                        ProvinceWide = string.IsNullOrEmpty(inputRow.ProvinceWide) ? false : (inputRow.ProvinceWide.Equals("1") || inputRow.ProvinceWide.Equals("true")),
                        SupplierCommodityCode = inputRow.SupplierCommodityID,
                        UniqueRegistrationReferenceNumber = inputRow.UniqueRegistrationReferenceNumber
                    };

                    supplierCommodities.Add(supplierCommodity);
                }
                catch (Exception e)
                {
                    mappingFailures.Add($"Message:{e.Message} - StackTrace:{e.StackTrace}");
                }
            }

            return supplierCommodities;
        }

        public List<nvi_commoditygroups> CheckIfSupplierCommodityGroupExistInCrm(int? commodityGroupID)
        {
            if (commodityGroupID == null)
            {
                return new List<nvi_commoditygroups>();
            }

            var matchingSupplierGroups = groupedSupplierCommodityGroups[commodityGroupID.Value];

            var existingSupplierGroupsById = matchingSupplierGroups.Select(e => new nvi_commoditygroups() { Id = e, nvi_commoditygroupsId = e }).ToList();

            return existingSupplierGroupsById;
        }

        private List<KeyValuePair<int, Guid>> GetExistingSupplierCommodityGroups()
        {

            Trace.WriteLine("Fetching existing supplier commodity groups");

            var a = DateTime.Now;
            var commodityGroupsFromDb = crmDatabase.nvsp_GetExistingCommodityGroups().ToList();
            var b = DateTime.Now;

            Trace.WriteLine($"{commodityGroupsFromDb.Count} fetched in {(b-a)}");

            return commodityGroupsFromDb.Select(e => new KeyValuePair<int, Guid>(e.nvi_commoditygroupid ?? 0, e.nvi_commoditygroupsId)).ToList();

        }


        public nvi_commoditygroups SetSupplierCommodityGroup(SupplierCommodity SupplierCommodityGroup)
        {
            
            try
            {
                var suppliercommoditygroup = new nvi_commoditygroups();

                EntityReference supplier = !string.IsNullOrEmpty(SupplierCommodityGroup.UniqueRegistrationReferenceNumber) ?
                                                                    GetSupplierEntityOnCRM(SupplierCommodityGroup.UniqueRegistrationReferenceNumber) : new EntityReference();

                suppliercommoditygroup.nvi_CommodityGroupID = !string.IsNullOrEmpty(SupplierCommodityGroup.CommodityGroupId) ? int.Parse(SupplierCommodityGroup.CommodityGroupId) : (int?)null;
                suppliercommoditygroup.nvi_CreatedDate = SupplierCommodityGroup.CreatedDate != null ? Convert.ToDateTime(SupplierCommodityGroup.CreatedDate) : (DateTime?)null;
                suppliercommoditygroup.nvi_EditDate = SupplierCommodityGroup.EditDate != null ? Convert.ToDateTime(SupplierCommodityGroup.EditDate) : (DateTime?)null;
                suppliercommoditygroup.nvi_IsActive = SupplierCommodityGroup.IsActive != null ? SupplierCommodityGroup.IsActive : (bool?)null;
                suppliercommoditygroup.nvi_lastdatemodified = SupplierCommodityGroup.LastDateModified != null ? Convert.ToDateTime(SupplierCommodityGroup.LastDateModified) : (DateTime?)null;
                suppliercommoditygroup.nvi_NationWide = SupplierCommodityGroup.NationWide != null ? SupplierCommodityGroup.NationWide : (bool?)null;
                suppliercommoditygroup.nvi_ProvinceWide = SupplierCommodityGroup.ProvinceWide != null ? SupplierCommodityGroup.ProvinceWide : (bool?)null;
                suppliercommoditygroup.nvi_suppliercommoditycode = SupplierCommodityGroup.SupplierCommodityCode.ToString();
                suppliercommoditygroup.nvi_name = SupplierCommodityGroup.Name;

                //Link Commodity Group to Supplier 
                if (supplier != null && supplier.Id != Guid.Empty)
                {
                    suppliercommoditygroup.nvi_supplierId = supplier;
                }

                suppliercommoditygroup.nvi_uniqueregistrationreferencenumber = !string.IsNullOrEmpty(SupplierCommodityGroup.UniqueRegistrationReferenceNumber) ? SupplierCommodityGroup.UniqueRegistrationReferenceNumber : string.Empty;




                return suppliercommoditygroup;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return null;
            }
        }

        private List<KeyValuePair<string, Guid>> GetExistingCommodities()
        {
            Trace.WriteLine("Fetching existing commodities");
            var a = DateTime.Now;
            var commodityProcResults = crmDatabase.nvsp_GetExistingCommoditiesWithCodes().ToList();
            var b = DateTime.Now;
            var commodities = commodityProcResults.Select(e => new KeyValuePair<string, Guid>(e.nvi_commoditycode, e.nvi_commodityid)).ToList();

            Trace.WriteLine($"{commodityProcResults.Count} fetched in {(b - a)}");

            return commodities;

        }



        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");
            var a = DateTime.Now;
            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();
            var b = DateTime.Now;

            Trace.WriteLine($"{suppliersFromDb.Count} fetched in {(b - a)}");

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }


        public void MapCommodityCollectionEntitiesToCommodityGroup(List<nvi_commodity> commodities, nvi_commoditygroups suppliercommoditygroup)
        {


            if (commodities != null && commodities.Count > 0)
            {
                foreach (nvi_commodity commodity in commodities)
                {
                    commodity.nvi_commoditygroupId = suppliercommoditygroup.ToEntityReference();

                    UpdateRequest updateCommodityRequest = new UpdateRequest()
                    {
                        Target = commodity,

                    };
                    updateRequests.Add(updateCommodityRequest);
                }
            }

        }

        public ExecuteMultipleRequest CommodityBatchingRequest()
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

        public nvi_commodity GetCommodityByCommodityGroupId(int? commodityId)
        {
            if (commodityId == null)
            {
                return null;
            }

            string commodityClassIdString = commodityId.Value.ToString();

            var matchingCommodities = groupedCommodities[commodityClassIdString];

            var linkedCommodities = matchingCommodities.Select(c => new nvi_commodity() { Id = c, nvi_commodityId = c }).ToList();

            var commodity = linkedCommodities.FirstOrDefault();

            return commodity;
        }

        public List<nvi_commodity> GetCommoditiesLinkedToCommodityGroup(int? commodityClassId)
        {
            if (commodityClassId == null)
            {
                return new List<nvi_commodity>();
            }

            string commodityClassIdString = commodityClassId.Value.ToString();

            var matchingCommodities = groupedCommodities[commodityClassIdString];

            var linkedCommodities = matchingCommodities.Select(c => new nvi_commodity() { Id = c, nvi_commodityId = c }).ToList();

            return linkedCommodities;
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

        public Guid CreateNew(SqlConnection sqlConn, SupplierCommodity supplierCommodity, nvi_commoditygroups suppliercommoditygroup)
        {
            Guid supplierCommodityGroupId = new Guid();
            try
            {
                supplierCommodityGroupId = service.Create(suppliercommoditygroup);
            }
            catch (Exception ex)
            {

                InsertErrorRow(sqlConn, "nvi_commoditygroups", supplierCommodity.CommodityGroupId.ToString(), suppliercommoditygroup.Id, "Update", ex.Message);

            }

            return supplierCommodityGroupId;
        }
    }
}
