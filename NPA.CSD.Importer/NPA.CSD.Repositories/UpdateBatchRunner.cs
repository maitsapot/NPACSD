using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class UpdateBatchRunner
    {
        private SemaphoreSlim _batcher;
        private IOrganizationService _service;
        private IRepoStatistics _stats;
        private int _count, _overallCount;
        private string _identifier;
        private IImportConfiguration _config;
        private List<Task<CrmBatch>> _supplierThreads;
        private List<ErrorResult> _failures;
        private bool _overrideUpdateEnabled;

        public UpdateBatchRunner(IOrganizationService service, IImportConfiguration config, IRepoStatistics stats,string identifier = null, bool overrideUpdateEnabled = false)
        {
            _service = service;
            _config = config;
            _stats = stats;
            _batcher = new SemaphoreSlim(config.semaInitial,config.semaMax);
            _identifier = identifier;
            _supplierThreads = new List<Task<CrmBatch>>();
            _failures = new List<ErrorResult>();
            _count = 0;
            _overallCount = 0;
            _overrideUpdateEnabled = overrideUpdateEnabled;
        }
        public async System.Threading.Tasks.Task<CrmBatch> ExecuteBatch(CrmBatch batch)
        {
            await _batcher.WaitAsync();

            try
            {
                batch.Response = await System.Threading.Tasks.Task.Run(() => 
                { 
                    ExecuteMultipleResponse response =  (ExecuteMultipleResponse)_service.Execute(batch.Request);

                    if (response.IsFaulted)
                    {
                        foreach (var updateResponse in response.Responses)
                        {
                            if (updateResponse.Fault != null)
                            {
                                var updateReq = batch.Request.Requests.ElementAt(updateResponse.RequestIndex) as UpdateRequest;
                                var entity = updateReq.Target;
                                var identifier = GetEntityIdentifier(entity);

                                var errorResult = new UpdateErrorResult
                                {
                                    Identifier = identifier,
                                    Fault = updateResponse.Fault,
                                    RecordType = entity.LogicalName
                                };

                                Trace.WriteLine($"Error on {entity.LogicalName} for {identifier}: {updateResponse.Fault.Message}");

                                _failures.Add(errorResult);
                            }
                        }
                    }
                    
                    _stats.updateBatchesCompleted++;
                    _count++;
                    Trace.WriteLine($"{DateTime.Now}:Update\t{_identifier ?? ""}\t{_count:0000}/{_overallCount:0000}");
                    return response;
                });

                return batch;
                
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                _batcher.Release();
            }
        }

        public async System.Threading.Tasks.Task QueueBatches(List<UpdateRequest> supplierUpdateRequests)
        {
            DateTime updateStart = DateTime.Now;

            if (_config.updateEnabled || _overrideUpdateEnabled)
            {
                await Task.Run(() =>
                {
                    var updateBatches = supplierUpdateRequests
                    .Select((req, index) => new { req, index })
                    .GroupBy(x => x.index / _config.batchSize, x => x.req)
                    .Select(x =>
                    {
                        var req = new ExecuteMultipleRequest
                        {
                            Settings = new ExecuteMultipleSettings
                            {
                                ContinueOnError = true,
                                ReturnResponses = true
                            },
                            Requests = new OrganizationRequestCollection()
                        };

                        req.Requests.AddRange(x.Select(y => y).ToArray());

                        return req;
                    })
                    .Select(x => new CrmBatch
                    {
                        Request = x
                    }).ToList();

                    foreach (var req in updateBatches)
                    {
                        _supplierThreads.Add(ExecuteBatch(req));
                    }

                    _overallCount = _supplierThreads.Count;
                });
                
            }
        }

        public async Task ProcessBatches()
        {
            await System.Threading.Tasks.Task.WhenAll<CrmBatch>(_supplierThreads.ToArray());
            await ProcessFailures();
        }

        private static List<ErrorResult> ConvertToErrorResults(List<CrmBatch> errorBatches)
        {
            var errorResults = new List<ErrorResult>();

            foreach (var batch in errorBatches)
            {
                foreach (var response in batch.Response.Responses)
                {
                    if (response.Fault != null)
                    {
                        var createReq = batch.Request.Requests.ElementAt(response.RequestIndex) as CreateRequest;
                        var entity = createReq.Target;
                        var identifier = GetEntityIdentifier(entity);

                        var errorResult = new InsertErrorResult
                        {
                            Identifier = identifier,
                            Fault = response.Fault,
                            RecordType = entity.LogicalName
                        };

                        errorResults.Add(errorResult);
                    }
                }
            }

            return errorResults;
        }

        private static string GetEntityIdentifier(Entity entity)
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

        private async Task ProcessFailures()
        {
            await Task.Run(() =>
            {
                using (var csdDatabase = new CSDCRMAdapterEntities())
                {
                    foreach (var fail in _failures)
                    {
                        csdDatabase.uspSaveCSDImportError(fail.RecordType, fail.OperationType.ToString(), fail.Fault.Timestamp, fail.Fault.Message, fail.Fault.TraceText, fail.Fault.ToString());
                    }
                }
            });
            
        }

    }
}
