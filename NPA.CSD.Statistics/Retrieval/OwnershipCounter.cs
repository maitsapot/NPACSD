using NPA.CSD.Interfaces;
using NPA.CSD.RawConnector;
using NPA.XRM.EF;
using System.Linq;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Retrieval
{
    public class OwnershipCounter : IOwnershipCounter
    {

        public async Task<int?> GetOwnershipCrmCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var crmDatabase = new CRMPROC_MSCRMEntities())
                {
                    var crmCountResult = crmDatabase.nvsp_GetOwnershipForSupplierCount(supplierNumber);

                    return crmCountResult.FirstOrDefault();
                }
            });
        }

        public async Task<int?> GetOwnershipCsdCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var csdDatabase = new CSDStgV2_SyncEntities())
                {
                    var csdCountResult = csdDatabase.uspGetSupplierOwnershipCount(supplierNumber);

                    return csdCountResult.FirstOrDefault();
                }
            });
        }
    }
}
