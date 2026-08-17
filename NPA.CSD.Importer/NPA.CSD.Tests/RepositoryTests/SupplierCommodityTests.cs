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
    /// Summary description for EmptyTest
    /// </summary>
    [TestClass]
    public class SupplierCommodityTests
    {
        public SupplierCommodityTests()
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
        public void SetSupplierSupplierCommodityNonNaturals_GivenEmptySupplierCommodity_NoErrorThrown()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity();
            var entity = new nvi_commoditygroups();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration());

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);


        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenCommodityGroupId_CommodityGroupIdMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                CommodityGroupId = "45564"
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity["nvi_suppliercommoditygroupidentifier"] as string == supplierCommodity.CommodityGroupId, $"Expected: {supplierCommodity.CommodityGroupId} Got: {updatedEntity.nvi_CommodityGroupID}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenCreatedDate_CreatedDateMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                CreatedDate = new DateTime(2016,5,4)
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_CreatedDate == supplierCommodity.CreatedDate, $"Expected: {supplierCommodity.CreatedDate} Got: {updatedEntity.nvi_CreatedDate}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenEditDate_EditDateMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                EditDate = new DateTime(2014,2,5)
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_EditDate == supplierCommodity.EditDate, $"Expected: {supplierCommodity.EditDate} Got: {updatedEntity.nvi_EditDate}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenIsActive_IsActiveMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                IsActive = true
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_IsActive == supplierCommodity.IsActive, $"Expected: {supplierCommodity.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                LastDateModified = new DateTime(2018,7,5)
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified == supplierCommodity.LastDateModified, $"Expected: {supplierCommodity.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenName_NameMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                Name = "dfadfas"
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_name == supplierCommodity.Name, $"Expected: {supplierCommodity.Name} Got: {updatedEntity.nvi_name}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenNationWide_NationWideMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                NationWide = true
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_NationWide == supplierCommodity.NationWide, $"Expected: {supplierCommodity.NationWide} Got: {updatedEntity.nvi_NationWide}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenProvinceWide_ProvinceWideMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                ProvinceWide = true
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_ProvinceWide == supplierCommodity.ProvinceWide, $"Expected: {supplierCommodity.ProvinceWide} Got: {updatedEntity.nvi_ProvinceWide}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenSupplierCommodityCode_SupplierCommodityCodeMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                SupplierCommodityCode = 45646
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_suppliercommoditycode == supplierCommodity.SupplierCommodityCode.ToString(), $"Expected: {supplierCommodity.SupplierCommodityCode} Got: {updatedEntity.nvi_suppliercommoditycode}");
        }

        [TestMethod]
        public void SetSupplierCommodityGroup_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            SupplierCommodity supplierCommodity = new SupplierCommodity()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new nvi_commoditygroups();

            var repo = new SupplierCommodityGroupRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierCommodityGroup(supplierCommodity);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == supplierCommodity.UniqueRegistrationReferenceNumber, $"Expected: {supplierCommodity.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }

    }
}
