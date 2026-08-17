using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using Moq;
using NPA.Bindings;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using NPA.CSD.Repositories;

namespace NPA.CSD.RepositoryTests
{
    
using NPA.CSD.Importer;
    /// <summary>
    /// Summary description for EmptyTest
    /// </summary>
    [TestClass]
    public class CommodityTests
    {
        public CommodityTests()
        {
            //
            // TODO: Add constructor logic here
            //
            orgService = MockCrmService.Create();
        }

        IOrganizationService orgService;

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenEmptyCommodityObject_NoErrorThrown()
        {
            Commodity Commodity = new Commodity();
            var entity = new nvi_commodity();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new CommodityRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var commodityClass = new EntityReference();

            var updatedEntity = repo.SetCommodity(Commodity, 0,0);


        }

        [TestMethod]
        public void SetCommodity_GivenClassId_ClassIdMapped()
        {
            Commodity Commodity = new Commodity()
            {
                ClassId = 464
            };
            var entity = new nvi_commodity();

            var repo = new CommodityRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var commodityClass = new EntityReference();

            var updatedEntity = repo.SetCommodity(Commodity, 0,0);

            Assert.IsTrue(updatedEntity.nvi_commodityclassid == Commodity.ClassId.ToString(), $"Expected: {Commodity.ClassId} Got: {updatedEntity.nvi_commodityclassid}");
        }

        [TestMethod]
        public void SetCommodity_GivenCode_CodeMapped()
        {
            Commodity Commodity = new Commodity()
            {
                Code = "dsafdsa"
            };
            var entity = new nvi_commodity();

            var repo = new CommodityRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var commodityClass = new EntityReference();

            var updatedEntity = repo.SetCommodity(Commodity, 0,0);

            Assert.IsTrue(updatedEntity.nvi_commoditycode == Commodity.Code, $"Expected: {Commodity.Code} Got: {updatedEntity.nvi_commoditycode}");
        }

        [TestMethod]
        public void SetCommodity_GivenEffectiveDate_EffectiveDateMapped()
        {
            Commodity Commodity = new Commodity()
            {
                EffectiveDate = new DateTime(2018,5,6)
            };
            var entity = new nvi_commodity();

            var repo = new CommodityRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var commodityClass = new EntityReference();

            var updatedEntity = repo.SetCommodity(Commodity, 0,0);

            Assert.IsTrue(updatedEntity.nvi_effectivedate == Commodity.EffectiveDate, $"Expected: {Commodity.EffectiveDate} Got: {updatedEntity.nvi_effectivedate}");
        }

        [TestMethod]
        public void SetCommodity_GivenIsActive_IsActiveMapped()
        {
            Commodity Commodity = new Commodity()
            {
                IsActive = true
            };
            var entity = new nvi_commodity();

            var repo = new CommodityRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var commodityClass = new EntityReference();

            var updatedEntity = repo.SetCommodity(Commodity, 0,0);

            Assert.IsTrue(updatedEntity.nvi_isactive == Commodity.IsActive, $"Expected: {Commodity.IsActive} Got: {updatedEntity.nvi_isactive}");
        }

        [TestMethod]
        public void SetCommodity_GivenName_NameMapped()
        {
            Commodity Commodity = new Commodity()
            {
                Name = "adsfasdf"
            };
            var entity = new nvi_commodity();

            var repo = new CommodityRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var commodityClass = new EntityReference();

            var updatedEntity = repo.SetCommodity(Commodity, 0,0);

            Assert.IsTrue(updatedEntity.nvi_name == Commodity.Name, $"Expected: {Commodity.Name} Got: {updatedEntity.nvi_name}");
        }

    }
}
