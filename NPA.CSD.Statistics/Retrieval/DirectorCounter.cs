using NPA.CSD.Interfaces;
using NPA.CSD.RawConnector;
using NPA.XRM.EF;
using System.Linq;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Retrieval
{
    public class DirectorCounter : IDirectorCounter
    {

        public async Task<int?> GetDirectorCrmCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var crmDatabase = new CRMPROC_MSCRMEntities())
                {
                    var crmCountResult = crmDatabase.nvsp_GetDirectorForSupplierCount(supplierNumber);

                    return crmCountResult.FirstOrDefault();
                }
            });
        }

        public async Task<int?> GetDirectorCsdCount(string supplierNumber)
        {
            return await Task.Run(() =>
            {
                using (var csdDatabase = new CSDStgV2_SyncEntities())
                {
                    var csdCountResult = csdDatabase.uspGetDirectorGroupCount(supplierNumber);

                    return csdCountResult.FirstOrDefault();
                }
            });
        }
    }
}
