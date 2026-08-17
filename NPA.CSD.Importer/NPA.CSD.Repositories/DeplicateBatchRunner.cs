using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.XRM.EF;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class DeplicateBatchRunner
    {
        private SemaphoreSlim _batcher;

        private IRepoStatistics _stats;
        private int _count, _overallCount;

        private IImportConfiguration _config;
        private List<Task> _duplicateThreads;


        public DeplicateBatchRunner(IImportConfiguration config, IRepoStatistics stats)
        {


            _config = config;
            _stats = stats;
            _batcher = new SemaphoreSlim(config.semaInitial,config.semaMax);
            _duplicateThreads = new List<Task>();
            _count = 0;
            _overallCount = 0;
        }

        public async System.Threading.Tasks.Task ExecuteBatch(int commodityGroupId)
        {
            await _batcher.WaitAsync();

            try
            {
                await System.Threading.Tasks.Task.Run(() => 
                {
                    Trace.WriteLine($"{DateTime.Now}:S\t{commodityGroupId}\t{_count:0000}/{_overallCount:0000}");
                    using (CRMPROC_MSCRMEntities crmDbConn = new CRMPROC_MSCRMEntities())
                    {
                        crmDbConn.nvsp_RemoveDuplicatesForCommodityGroup(commodityGroupId);
                    }

                    
                    _stats.insertBatchesCompleted++;
                    _count++;
                    Trace.WriteLine($"{DateTime.Now}:D\t{commodityGroupId}\t{_count:0000}/{_overallCount:0000}");
                });
                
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

        public async System.Threading.Tasks.Task QueueBatches(List<int> commodityGroupIds)
        {
            DateTime insertStart = DateTime.Now;

            if (_config.deleteEnabled)
            {
                await Task.Run(() =>
                {
                   

                    foreach (var groupId in commodityGroupIds)
                    {
                        _duplicateThreads.Add(ExecuteBatch(groupId));
                    }
                    _overallCount = _duplicateThreads.Count;
                });

            }
        }

        public async Task ProcessBatches()
        {
            await System.Threading.Tasks.Task.WhenAll(_duplicateThreads.ToArray());
        }
    }
}
