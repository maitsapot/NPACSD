using NPA.CSD.Interfaces;
using NPA.CSD.RawConnector;
using NPA.XRM.EF;
using System.Linq;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Retrieval
{
    public class ContactCounter : IContactCounter
    {

        public async Task<int?> GetContactCrmCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var crmDatabase = new CRMPROC_MSCRMEntities())
                {
                    var crmCountResult = crmDatabase.nvsp_GetContactForSupplierCount(supplierNumber);

                    return crmCountResult.FirstOrDefault();
                }
            });
        }

        public async Task<int?> GetContactCsdCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var csdDatabase = new CSDStgV2_SyncEntities())
                {
                    var csdCountResult = csdDatabase.uspGetSupplierContactCount(supplierNumber);

                    return csdCountResult.FirstOrDefault();
                }
            });
        }
    }
}
