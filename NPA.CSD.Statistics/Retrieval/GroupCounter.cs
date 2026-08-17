using NPA.CSD.Interfaces;
using NPA.CSD.RawConnector;
using NPA.XRM.EF;
using System.Linq;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Retrieval
{
    public class GroupCounter : IGroupCounter
    {

        public async Task<int?> GetGroupCrmCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var crmDatabase = new CRMPROC_MSCRMEntities())
                {
                    var crmCountResult = crmDatabase.nvsp_GetGroupForSupplierCount(supplierNumber);

                    return crmCountResult.FirstOrDefault();
                }
            });
        }

        public async Task<int?> GetGroupCsdCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var csdDatabase = new CSDStgV2_SyncEntities())
                {
                    var csdCountResult = csdDatabase.uspGetSupplierGroupCount(supplierNumber);

                    return csdCountResult.FirstOrDefault();
                }
            });
        }
    }
}
