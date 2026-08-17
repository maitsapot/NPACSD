using NPA.CSD.Interfaces;
using NPA.CSD.Objects.Helper;
using System;
using System.Threading;

namespace NPA.CSD.Repositories
{
    public class OverallBatchRunner
    {
        private SemaphoreSlim _batcher;
        private SupplierCommodityRepository _repo;

        public OverallBatchRunner(SupplierCommodityRepository repo ,IImportConfiguration config)
        {
            _batcher = new SemaphoreSlim(config.overallSemaInitial,config.overallSemaMax);
            _repo = repo;
        }

        public async System.Threading.Tasks.Task ExecuteBatch(SupplierWithCount supplierNumber)
        {
            await _batcher.WaitAsync();

            try
            {
                await _repo.ImportGroupBySupplier(supplierNumber);
                
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                _batcher.Release();
            }
        }

    }
}
