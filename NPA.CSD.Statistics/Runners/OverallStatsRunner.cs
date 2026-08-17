using NPA.CSD.Interfaces;
using NPA.CSD.Statistics.Lookups;
using NPA.CSD.Statistics.Retrieval;
using NPA.CSD.Statistics.Upsert;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Runners
{
    public class OverallStatsRunner
    {
        private SemaphoreSlim _batcher;
        private IGroupItemCounter groupItemCounter;
        private IAddressCounter addressCounter;
        private IContactCounter contactCounter;
        private IOwnershipCounter ownershipCounter;
        private IDirectorCounter directorCounter;
        private IGroupCounter groupCounter;
        private IImportConfiguration config;
        private int count;

        public OverallStatsRunner(IImportConfiguration config)
        {
            Trace.WriteLine($"Stat Runner Starting");
            this.config = config;
            _batcher = new SemaphoreSlim(this.config.semaStatInit,this.config.semaStatMax);
            groupItemCounter = new GroupItemCounter();
            addressCounter = new AddressCounter();
            contactCounter = new ContactCounter();
            ownershipCounter = new OwnershipCounter();
            directorCounter = new DirectorCounter();
            groupCounter = new GroupCounter();
            count = 0;
            Trace.WriteLine($"Stat Runner Ready");
        }
        public async Task ExecuteBatch(string supplierNumber)
        {
            await _batcher.WaitAsync();

            try
            {
                
                var statsSetter = new OverallStatsSetter(this.config);

                Trace.WriteLine($"{count:0000000}\t{supplierNumber}:\t{StatsRunnerStatus.Started}");

                await Task.Run(async () =>
                {
                    int crmCount = await groupItemCounter.GetGroupItemCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await groupItemCounter.GetGroupItemCsdCount(supplierNumber) ?? 0;

                    await statsSetter.SetSupplierGroupItemStats(supplierNumber,crmCount,sitaCount);
                });

                await Task.Run(async () =>
                {
                    int crmCount = await addressCounter.GetAddressCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await addressCounter.GetAddressCsdCount(supplierNumber) ?? 0;

                    await statsSetter.SetSupplierAddressStats(supplierNumber,crmCount,sitaCount);
                });
                
                await Task.Run(async () =>
                {
                    int crmCount = await contactCounter.GetContactCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await contactCounter.GetContactCsdCount(supplierNumber) ?? 0;

                    await statsSetter.SetSupplierContactStats(supplierNumber,crmCount,sitaCount);
                });

                await Task.Run(async () =>
                {
                    int crmCount = await ownershipCounter.GetOwnershipCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await ownershipCounter.GetOwnershipCsdCount(supplierNumber) ?? 0;

                    await statsSetter.SetSupplierOwnershipStats(supplierNumber,crmCount,sitaCount);
                });

                await Task.Run(async () =>
                {
                    int crmCount = await directorCounter.GetDirectorCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await directorCounter.GetDirectorCsdCount(supplierNumber) ?? 0;

                    await statsSetter.SetSupplierDirectorStats(supplierNumber,crmCount,sitaCount);
                });

                await Task.Run(async () =>
                {
                    int crmCount = await groupCounter.GetGroupCrmCount(supplierNumber) ?? 0;
                    int sitaCount = await groupCounter.GetGroupCsdCount(supplierNumber) ?? 0;

                    await statsSetter.SetSupplierGroupStats(supplierNumber,crmCount,sitaCount);
                });

                count++;

                Trace.WriteLine($"{count:0000000}\t{supplierNumber}:\t{StatsRunnerStatus.Complete}");
                
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"{count:0000000}\t{supplierNumber}:\t{StatsRunnerStatus.Error}");
                throw;
            }
            finally
            {
                _batcher.Release();
            }
        }

    }
}
