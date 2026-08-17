using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using Moq;
using NPA.Bindings;
using NPA.CSD.Importer;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using NPA.CSD.Repositories;

namespace NPA.CSD.RepositoryTests
{
    /// <summary>
    /// Summary description for GroupItemTests
    /// </summary>
    [TestClass]
    public class GroupItemTests
    {
        public GroupItemTests()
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
        public void SetSupplierCommodityGroupItem_GivenEmptySupplierCommodityGroupItem_NoErrorThrown()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem();
            var entity = new nvi_commoditygroupitem();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);


        }

        [TestMethod]
        public void SetSupplierCommodityGroupItem_GivenCommodityCode_CommodityCodeMapped()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem()
            {
                CommodityCode = "254234"
            };
            var entity = new nvi_commoditygroupitem();

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);

            Assert.IsTrue(updatedEntity.nvi_CommodityId != null, $"Got: {updatedEntity.nvi_CommodityId}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroupItem_GivenCommodityGroupItemId_CommodityGroupItemIdMapped()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem()
            {
                CommodityGroupItemId = "5465"
            };
            var entity = new nvi_commoditygroupitem();

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);

            Assert.IsTrue(updatedEntity.nvi_CommodityGroupId != null, $"{updatedEntity.nvi_CommodityGroupId}");
        }

       

        [TestMethod]
        public void SetSupplierCommodityGroupItem_GivenItemCreatedDate_ItemCreatedDateMapped()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem()
            {
                ItemCreatedDate = new DateTime(2017,4,5)
            };
            var entity = new nvi_commoditygroupitem();

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ItemCreatedDate == commodityGroupItem.ItemCreatedDate, $"Expected: {commodityGroupItem.ItemCreatedDate} Got: {updatedEntity.nvi_ItemCreatedDate}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroupItem_GivenItemEditDate_ItemEditDateMapped()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem()
            {
                ItemEditDate = new DateTime(2017, 4, 5)
            };
            var entity = new nvi_commoditygroupitem();

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ItemEditDate == commodityGroupItem.ItemEditDate, $"Expected: {commodityGroupItem.ItemEditDate} Got: {updatedEntity.nvi_ItemEditDate}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroupItem_GivenItemLastDateModified_ItemLastDateModifiedMapped()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem()
            {
                ItemLastDateModified = new DateTime(2017, 4, 5)
            };
            var entity = new nvi_commoditygroupitem();

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ItemLastDateModified == commodityGroupItem.ItemLastDateModified, $"Expected: {commodityGroupItem.ItemLastDateModified} Got: {updatedEntity.nvi_ItemLastDateModified}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroupItem_GivenSupplierCommodityGroupItemId_SupplierCommodityGroupItemIdMapped()
        {
            SupplierCommodityGroupItem commodityGroupItem = new SupplierCommodityGroupItem()
            {
                SupplierCommodityGroupItemId = "4654"
            };
            var entity = new nvi_commoditygroupitem();

            var repo = new GroupItemsRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroupItem(commodityGroupItem, 0,0);

            Assert.IsTrue(updatedEntity.nvi_SupplierCommodityGroupItemID == commodityGroupItem.SupplierCommodityGroupItemId, $"Expected: {commodityGroupItem.SupplierCommodityGroupItemId} Got: {updatedEntity.nvi_SupplierCommodityGroupItemID}");
        }

    }
}
