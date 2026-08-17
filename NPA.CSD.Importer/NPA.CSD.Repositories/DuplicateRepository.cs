using Microsoft.Xrm.Sdk;
using NPA.Bindings;
using NPA.CSD.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class DuplicateRepository : BaseRepository,IDuplicateRepository
    {
        List<int> existingSupplierCommodityGroups = new List<int>();

        public DuplicateRepository(IImportConfiguration config) : base(config)
        {
            _config = config;
            Trace.WriteLine("Initializing Duplicate Repository");
            Trace.WriteLine($"{DateTime.Now}");
            existingSupplierCommodityGroups = GetExistingSupplierCommodityGroups();
            stats = new RepoStatistics("duplicate");
        }

        public async Task RemoveGroupItemDuplicates()
        {
            var duplicateRunner = new DeplicateBatchRunner(_config,stats);

            await duplicateRunner.QueueBatches(existingSupplierCommodityGroups);
            await duplicateRunner.ProcessBatches();
        }

        private List<int> GetExistingSupplierCommodityGroups()
        {
            Trace.WriteLine("Getting existing supplier commodity groups");

            var commGroups = crmDatabase.nvsp_GetExistingCommodityGroupsForDeduplication().ToList();

            Trace.WriteLine($"Commodity Groups extracted: {commGroups.Count}");

            var crmRefs = commGroups
                .AsParallel()
                .Select(cg => cg.nvi_commoditygroupid ?? 0).ToList();

            crmRefs = crmRefs.Where(c => c != 0).ToList();

            Trace.WriteLine($"Commodity Groups cached: {crmRefs.Count}");

            return crmRefs;

        }
    }
}
