using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NPA.CSD.Interfaces;
using NPA.CSD.Repositories;
using System;
using System.Threading.Tasks;

namespace NPA.SSIS.Tests.IntegrationTests
{
    [TestClass]
    public class CsdStatsTests
    {
        [TestMethod]
        public void UpdateSupplierStat()
        {

            //MAAA0944302
            //crm 21586
            //csd 11543

            var config = new Mock<IImportConfiguration>();

            Task.Run(async() =>
            {
                var setter = new GroupItemStatSetter(config.Object);

                await setter.UpdateSupplierGroupItemStats("MAAA0667032",16364,12250);
            }).Wait();

            
        }
    }
}
