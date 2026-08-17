using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Statistics.Runners;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Services
{
    public class GroupStatsService
    {
        private CSDCRMAdapterEntities csdDatabase;
        private List<string> supplierNumbers;
        private IGroupItemStatSetter statSetter;
        private IImportConfiguration config;

        public GroupStatsService(IImportConfiguration config)
        {
            csdDatabase = new CSDCRMAdapterEntities();
            this.config = config;

        }

        public async Task SetSupplierGroupItemStats()
        {
            var results = csdDatabase.GetSupplierNumbers();

            supplierNumbers = results.ToList();

            var statsRunner = new GroupItemStatsRunner(config);
            List<Task> threads = new List<Task>();

            foreach (var supplier in supplierNumbers)
            {
                    
                threads.Add(statsRunner.ExecuteBatch(supplier));
                
            }


            await System.Threading.Tasks.Task.WhenAll(threads);
        }
    }
}
