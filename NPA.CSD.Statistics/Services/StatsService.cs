using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Statistics.Runners;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Services
{
    public class StatsService
    {
        private CSDCRMAdapterEntities csdDatabase;
        private List<string> supplierNumbers;
        private IImportConfiguration config;

        public StatsService(IImportConfiguration config)
        {
            csdDatabase = new CSDCRMAdapterEntities();
            this.config = config;

        }

        public async Task SetSupplierStats()
        {
            var results = csdDatabase.GetSupplierNumbers();

            supplierNumbers = results.ToList();

            var statsRunner = new OverallStatsRunner(config);
            List<Task> statsThreads = new List<Task>();

            foreach (var supplier in supplierNumbers)
            {
                Trace.WriteLine($"{supplier} queuing");    
                statsThreads.Add(statsRunner.ExecuteBatch(supplier));
                Trace.WriteLine($"{supplier} queued");
            }


            await System.Threading.Tasks.Task.WhenAll(statsThreads);
        }

        public async Task SetSupplierNumbers()
        {
            var supplierNumberRunner = new SupplierNumberStatsRunner(config);
            await supplierNumberRunner.ExecuteBatch();
        }
    }
}
