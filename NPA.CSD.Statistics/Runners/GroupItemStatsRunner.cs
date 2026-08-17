using NPA.CSD.Interfaces;
using NPA.CSD.Statistics.Lookups;
using NPA.CSD.Statistics.Retrieval;
using NPA.CSD.Statistics.Upsert;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Runners
{
    public class GroupItemStatsRunner
    {
        private SemaphoreSlim _batcher;
        private IGroupItemCounter groupItemCounter;
        private IImportConfiguration config;
        private int count;

        public GroupItemStatsRunner(IImportConfiguration config)
        {
            Trace.WriteLine($"Stat Runner Starting");
            this.config = config;
            _batcher = new SemaphoreSlim(this.config.semaStatInit,this.config.semaStatMax);
            groupItemCounter = new GroupItemCounter();
            count = 0;
            Trace.WriteLine($"Stat Runner Ready");
        }
        public async Task ExecuteBatch(string supplierNumber)
        {
            await _batcher.WaitAsync();

            try
            {
                
                var statsSetter = new GroupItemStatSetter(this.config);

                Trace.WriteLine($"{count:0000000}\t{supplierNumber}:\t{StatsRunnerStatus.Started}");

                await Task.Run(async () =>
                {
                    int crmCount = await groupItemCounter.GetGroupItemCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await groupItemCounter.GetGroupItemCsdCount(supplierNumber) ?? 0;

                    await statsSetter.UpdateSupplierGroupItemStats(supplierNumber,crmCount,sitaCount);
                });


                count++;

                Trace.WriteLine($"{count:0000000}\t{supplierNumber}:\t{StatsRunnerStatus.Complete}");
                
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"{count:0000000}\t{supplierNumber}:\t{StatsRunnerStatus.Error} - {ex.Message}");
                throw;
            }
            finally
            {
                _batcher.Release();
            }
        }

    }
}
