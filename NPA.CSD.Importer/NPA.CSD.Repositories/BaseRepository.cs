using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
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
    public class BaseRepository
    {
        public NPA.CSD.Interfaces.IImportConfiguration _config;

        public BaseRepository(NPA.CSD.Interfaces.IImportConfiguration config)
        {
            this._config = config;
            threads = new List<Task<CrmBatch>>();
        }

        public IRepoStatistics stats;
        public IOrganizationService service { get; set; }
        public List<CreateRequest> createRequests = new List<CreateRequest>();
        public List<UpdateRequest> updateRequests = new List<UpdateRequest>();
        public List<string> insertFailures = new List<string>();
        public List<string> updateFailures = new List<string>();
        public List<string> mappingFailures = new List<string>();

        public List<string> results = new List<string>();
        public CSDCRMAdapterEntities csdDatabase = new CSDCRMAdapterEntities();
        public CRMPROC_MSCRMEntities crmDatabase = new CRMPROC_MSCRMEntities();
        public string importType = "unknown";

        public string batchSizeString;
        public int batchSize;

        Guid batchId = Guid.NewGuid();
        Guid updateBatchId = Guid.NewGuid();
        Guid mappingBatchId = Guid.NewGuid();

        public DateTime? startDate;
        public DateTime? endDate;
        private object insertEnabled;

        List<Task<CrmBatch>> threads;
        InsertBatchRunner runner;

        public Entity GetImportDateConfiguration(IOrganizationService service)
        {
            _config.dateConfigName = ConfigurationManager.AppSettings.Get("importDateConfig");

            var dateConfigQuery = new QueryExpression
            {
                EntityName = "nvi_importdateconfiguration",
                ColumnSet = new ColumnSet(true),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_name", ConditionOperator.Equal,_config.dateConfigName)
                    }
                }
            };

            var dateConfig = service.RetrieveMultiple(dateConfigQuery).Entities.FirstOrDefault();

            return dateConfig;
        }

        public void ProcessBatchRequests()
        {
            DateTime insertStart = DateTime.Now;
            Trace.WriteLine("Processing Batches");

            WriteMappingResult(importType);

            batchSizeString = ConfigurationManager.AppSettings["crmBatchSize"];
            batchSize = string.IsNullOrEmpty(batchSizeString) ? 100 : int.Parse(batchSizeString);

            var insertEnabledSetting = ConfigurationManager.AppSettings["insertEnabled"];
            bool insertEnabled = string.IsNullOrEmpty(insertEnabledSetting) ? false : bool.Parse(insertEnabledSetting);

            Trace.WriteLine($"Insert On: {insertEnabled}");

            if (insertEnabled)
            {

                var insertBatches = createRequests.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

                var insertCount = createRequests.Count();

                var insertEntity = createRequests.FirstOrDefault();
                var tableName = insertEntity != null ? insertEntity.Target.LogicalName : "unknown";

                Trace.WriteLine($"{insertBatches.Count()} insert batches");

                int coresPerInsert = int.Parse(ConfigurationManager.AppSettings["coresPerInsert"]);

                var pOptions = new ParallelOptions()
                {
                    MaxDegreeOfParallelism = coresPerInsert
                };

                var batchCount = insertBatches.Count();

                int insertBatchesProcessed = 0;
                TimeSpan reportPeriod = TimeSpan.FromMinutes(0.1);

                using (new Timer(_ =>
                {                    
                    Trace.WriteLine($"{DateTime.Now}: Inserts processed = {insertBatchesProcessed}/{batchCount}");
                }, null, reportPeriod, reportPeriod))
                {
                    Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerInsert }, (i) =>
                    {
                        ConfigurationManager.RefreshSection("AppSettings");

                        var insertBatch = insertBatches.ElementAt(i);
                                                
                        ClientCredentials clientCredentials = new ClientCredentials();
                        clientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CRMUsername"];
                        clientCredentials.UserName.Password = ConfigurationManager.AppSettings["CRMPassword"];

                        var orgEndPoint = new Uri(ConfigurationManager.AppSettings["CRMOrganisationEndPoint"]);

                        using (var orgProxy = new OrganizationServiceProxy(ServiceConfigurationFactory.CreateManagement<IOrganizationService>(orgEndPoint), clientCredentials)
                        {
                            Timeout = TimeSpan.FromMinutes(20)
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

                                csdDatabase.uspSaveCSDImportError(entity.LogicalName, $"insert - {identifier}", f.Timestamp, f.Message, f.TraceText, f.ToString());
                            });
                        }


                        WriteInsertResult();
                        WriteFailures("insertFailures");

                        Interlocked.Increment(ref insertBatchesProcessed);
                    });
                }


                Trace.WriteLine($"Insert batches complete. {insertFailures.Count} failures");

            }

            var updateEnabledSetting = ConfigurationManager.AppSettings["updateEnabled"];
            bool updateEnabled = string.IsNullOrEmpty(updateEnabledSetting) ? false : bool.Parse(updateEnabledSetting);


            Trace.WriteLine($"Update On: {updateEnabled}");

            if (updateEnabled)
            {

                ConfigurationManager.RefreshSection("AppSettings");

                var updateBatches = updateRequests.Select((req, index) => new { req, index }).GroupBy(x => x.index / batchSize, x => x.req);

                Trace.WriteLine($"{updateBatches.Count()} update batches");
                DateTime updateStart = DateTime.Now;

                var updateCount = updateRequests.Count();

                var updateEntity = updateRequests.FirstOrDefault();
                var tableName = updateEntity != null ? updateEntity.Target.LogicalName : "unknown";

                int coresPerUpdate = int.Parse(ConfigurationManager.AppSettings["coresPerUpdate"]);

                var batchCount = updateBatches.Count();

                int updateBatchesProcessed = 0;
                TimeSpan reportPeriod = TimeSpan.FromMinutes(0.1);

                using (new Timer(_ => {
                    
                    Trace.WriteLine($"{DateTime.Now}: Updates processed = {updateBatchesProcessed}/{batchCount}");
                    }, null, reportPeriod, reportPeriod))
                {

                    Parallel.For(0, batchCount, new ParallelOptions() { MaxDegreeOfParallelism = coresPerUpdate }, (i) =>
                    {

                        var updateBatch = updateBatches.ElementAt(i);


                        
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
                        }

                        WriteUpdateResult();
                        WriteFailures("crmUpdate");

                        Interlocked.Increment(ref updateBatchesProcessed);
                    });
                }

                Trace.WriteLine($"Update batches complete. {updateFailures.Count} failures");
            }
        }

        public void WriteUpdateResult()
        {
            var updateImportResult = new Entity("nvi_importresult");

            updateImportResult["nvi_batchid"] = batchId.ToString();

            updateImportResult["nvi_name"] = $"{importType} - Update - {DateTime.Now.ToString()}";
            updateImportResult["nvi_importtype"] = GetImportType(importType);
            updateImportResult["nvi_failures"] = updateFailures.Count();
            updateImportResult["new_operationtime"] = DateTime.Now;

            int successCount = batchSize - updateFailures.Count();

            updateImportResult["nvi_successes"] = successCount;
            updateImportResult["nvi_importoperation"] = new OptionSetValue(917450001);

            service.Create(updateImportResult);
        }

        public void WriteInsertResult()
        {
            var insertImportResult = new Entity("nvi_importresult");

            insertImportResult["nvi_batchid"] = batchId.ToString();

            insertImportResult["nvi_name"] = $"{importType} - Insert - {DateTime.Now.ToString()}";
            insertImportResult["nvi_importtype"] = GetImportType(importType);
            insertImportResult["nvi_failures"] = insertFailures.Count();
            insertImportResult["new_operationtime"] = DateTime.Now;

            int successCount = batchSize - insertFailures.Count();

            insertImportResult["nvi_successes"] = successCount;
            insertImportResult["nvi_importoperation"] = new OptionSetValue(917450000);

            service.Create(insertImportResult);
        }

        public void WriteMappingResult(string action = null)
        {
            var mappingImportResult = new Entity("nvi_importresult");

            mappingImportResult["nvi_batchid"] = batchId.ToString();

            mappingImportResult["nvi_name"] = $"{importType} - Mapping - {DateTime.Now.ToString()}";
            mappingImportResult["nvi_importtype"] = GetImportType(importType);
            mappingImportResult["nvi_failures"] = mappingFailures.Count();
            mappingImportResult["new_operationtime"] = DateTime.Now;

            int successCount = (createRequests.Count() - updateRequests.Count());

            mappingImportResult["nvi_successes"] = successCount;
            mappingImportResult["nvi_importoperation"] = new OptionSetValue(917450002);//mapping


            service.Create(mappingImportResult);
        }

        public void WriteFailures(string action = null)
        {
            if (insertFailures.Count > 0)
            {
                action = string.IsNullOrEmpty(action) ? "general" : action;

                string failureFolder = ConfigurationManager.AppSettings["failureFolder"];

                string fileName = $"{DateTime.Now.ToString("yyyy-MM-dd")}.txt";

                var insertFullPath = $"{failureFolder}\\insert_{fileName}";

                File.AppendAllLines(insertFullPath, insertFailures);

                insertFailures.Clear();
            }

            if (updateFailures.Count > 0)
            {
                action = string.IsNullOrEmpty(action) ? "general" : action;

                string failureFolder = ConfigurationManager.AppSettings["failureFolder"];

                string fileName = $"{DateTime.Now.ToString("yyyy-MM-dd")}.txt";

                var updateFullPath = $"{failureFolder}\\update_{fileName}";

                File.AppendAllLines(updateFullPath, updateFailures);

                updateFailures.Clear();
            }
        }

        public void SuccessNotification(string type)
        {
            var successImport = new Entity("nvi_importnotification");

            successImport["nvi_name"] = DateTime.Now.ToString();
            successImport["nvi_importtype"] = GetImportType(type);
            successImport["nvi_successful"] = true;

            service.Create(successImport);
        }

        public static string GetEntityIdentifier(Entity entity)
        {
            switch (entity.LogicalName)
            {
                case Account.EntityLogicalName:
                    return entity.GetAttributeValue<string>("new_csdsuppliernr");
                case nvi_accreditation.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_accreditationbodycode");
                case nvi_adresses.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_supplieraddressid");
                case nvi_bankaccount.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_bankaccountcode");
                case nvi_class.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_commodityclassid");
                case nvi_commodity.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_commoditycode");
                case Contact.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_csdcontactid");
                case nvi_supplierdirectorflag.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_csdsupplierdirectorflagid");
                case new_director.EntityLogicalName:
                    return entity.GetAttributeValue<int>("nvi_directorid").ToString();
                case nvi_family.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_commodityfamilyid");
                case nvi_commoditygroupitem.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_suppliercommoditygroupitemid");
                case nvi_ownershipnonnaturals.EntityLogicalName:
                    return entity.GetAttributeValue<int>("nvi_ownershipnonnaturalid").ToString();
                case nvi_segment.EntityLogicalName:
                    return entity.GetAttributeValue<string>("nvi_commoditysegmentid");
                case nvi_commoditygroups.EntityLogicalName:
                    return entity.GetAttributeValue<int>("nvi_commoditygroupid").ToString();
                default:
                    return entity.LogicalName;
            }
        }

        private OptionSetValue GetImportType(string type)
        {
            
            switch (type)
            {
                case "commodity":
                    return new OptionSetValue(917450005);
                    
                case "commodityclass":
                    return new OptionSetValue(917450004);
                    
                case "family":
                    return new OptionSetValue(917450009);
                    
                case "segment":
                    return new OptionSetValue(917450012);
                    
                case "supplier":
                    return new OptionSetValue(917450000);
                    
                case "suppliercommoditygroup":
                    return new OptionSetValue(917450013);
                    
                case "commoditygroupitem":
                    return new OptionSetValue(917450010);
                    
                case "directorflag":
                    return new OptionSetValue(917450007);
                    
                case "address":
                    return new OptionSetValue(917450002);
                    
                case "contact":
                    return new OptionSetValue(917450005);
                    
                case "bankaccount":
                    return new OptionSetValue(917450003);
                    
                case "ownership":
                    return new OptionSetValue(917450011);
                    
                case "accreditation":
                    return new OptionSetValue(917450001);
                    
                case "all":
                    return new OptionSetValue(917450013);
                    
                case "director":
                    return new OptionSetValue(917450008);
                    
                default:
                    return null;
                    


            }
            
        }

        public void FailureNotification(string type, string errorMessage, string stackTrace, string exception)
        {
            stats.End();

            var failureImport = new Entity("nvi_importnotification");

            failureImport["nvi_name"] = DateTime.Now.ToString();
            failureImport["nvi_importtype"] = GetImportType(type);
            failureImport["nvi_message"] = errorMessage;
            failureImport["nvi_stacktrace"] = stackTrace;
            failureImport["nvi_exception"] = exception.Substring(0, exception.Length >= 18000 ? 18000 : exception.Length);
            failureImport["nvi_successful"] = false;


            service.Create(failureImport);
        }

        public TimeSpan GetRuntime(DateTime start)
        {
            return DateTime.Now - start;
        }

        public int GetRemaining(int done, int total)
        {
            return total - done;
        }

        public double GetSpeedPerMinute(TimeSpan runtime, int done)
        {
            return done / runtime.TotalMinutes;
        }

        public TimeSpan GetEstimateRemainingTime(double speedPerMinute, int remaining)
        {
            int minutesLeft = (int)Math.Round(remaining / speedPerMinute);

            return new TimeSpan(0, minutesLeft, 0);
        }

        public DateTime GetExpectedFinishTime(double minutes)
        {
            return DateTime.Now.AddMinutes(minutes);
        }
    }
}
