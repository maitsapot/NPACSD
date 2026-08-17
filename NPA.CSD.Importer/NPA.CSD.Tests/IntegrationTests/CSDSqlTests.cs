using Microsoft.VisualStudio.TestTools.UnitTesting;
using NPA.CSD.Connector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NPA.SSIS.Tests.IntegrationTests
{
    [Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
    public class CSDSqlTests
    {
        //[TestMethod]
        //public void CallGetSupplierInfo_SupplierInfoReturned()
        //{
        //    CSDCRMAdapterEntities csdDatabase = new CSDCRMAdapterEntities();
        //    var suppliers = csdDatabase.uspGetSupplierAccountInformation();
        //    Assert.IsTrue(suppliers != null);
        //}

        [TestMethod]
        public void GetCommodityItemsCountTest()
        {
            using (CSDCRMAdapterEntities csdDatabase = new CSDCRMAdapterEntities())
            {
                var totalRows = new System.Data.Entity.Core.Objects.ObjectParameter("TotalRows", 0);
                var currentDbItemCount = csdDatabase.uspGetMDSupplierCommodityGroupItemsCount(0, totalRows);

                Assert.IsTrue(Convert.ToInt32(totalRows.Value) > 0);
            }
        }

        [TestMethod]
        public void GetCommodityItemsLoopTest()
        {
            using (CSDCRMAdapterEntities csdDatabase = new CSDCRMAdapterEntities())
            {

                var start = DateTime.Now;

                var param = new System.Data.Entity.Core.Objects.ObjectParameter("TotalRows",0);
                var total = 14000000000;
                var increment = 100000;
                var batches = total / increment;

                var batchCount =  total / increment;

                Parallel.For(0, batches, new ParallelOptions() { MaxDegreeOfParallelism = 1000 }, x =>
                {
                    int? i = null;
                });

                var end = DateTime.Now;

                var runtime = end - start;

                Assert.IsTrue(true, $"Runtime {runtime} - Batches {batches}");
            }
        }

        [TestMethod]
        public void GetCommodityItemsLoopTestWithDelay()
        {
            using (CSDCRMAdapterEntities csdDatabase = new CSDCRMAdapterEntities())
            {
                var start = DateTime.Now;

                var param = new System.Data.Entity.Core.Objects.ObjectParameter("TotalRows", 0);
                var total = 14000000000;
                var increment =  4000000;
                var batches = total / increment;

                var batchCount = total / increment;

                Parallel.For(0, batches, new ParallelOptions() { MaxDegreeOfParallelism = 1000 }, x =>
                {
                    Thread.Sleep(42000);
                });

                var end = DateTime.Now;

                var runtime = end - start;

                Assert.IsTrue(true, $"Runtime {runtime} - Batches {batches}");
            }
        }
    }
}
