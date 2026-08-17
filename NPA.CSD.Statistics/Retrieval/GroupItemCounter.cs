using NPA.CSD.Interfaces;
using NPA.CSD.RawConnector;
using NPA.XRM.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Retrieval
{
    public class GroupItemCounter : IGroupItemCounter
    {

        public async Task<int?> GetGroupItemCrmCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var crmDatabase = new CRMPROC_MSCRMEntities())
                {
                    var crmCountResult = crmDatabase.nvsp_GetGroupItemsForSupplierCount(supplierNumber);

                    return crmCountResult.FirstOrDefault();
                }
            });
        }

        public async Task<int?> GetGroupItemCsdCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var csdDatabase = new CSDStgV2_SyncEntities())
                {
                    var csdCountResult = csdDatabase.uspGetSupplierGroupItemsCount(supplierNumber);

                    return csdCountResult.FirstOrDefault();
                }
            });
        }
    }
}
