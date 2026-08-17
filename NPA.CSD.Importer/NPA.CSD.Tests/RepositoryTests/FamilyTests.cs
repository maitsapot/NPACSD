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
    public class FamilyTests
    {
        public FamilyTests()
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
        public void SetCommodityFamily_GivenEmptyCommodityFamily_NoErrorThrown()
        {
            CommodityFamily family = new CommodityFamily();
            var entity = new nvi_family();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var segmentReference = new EntityReference("nvi_segment", Guid.Empty);

            var updatedEntity = repo.SetCommodityFamily(family, 0,0);


        }

        [TestMethod]
        public void SetCommodityFamily_GivenCode_CodeMapped()
        {
            CommodityFamily family = new CommodityFamily()
            {
                Code = "58465"
            };
            var entity = new nvi_family();

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetCommodityFamily(family, entity);

            Assert.IsTrue(updatedEntity.nvi_code == family.Code, $"Expected: {family.Code} Got: {updatedEntity.nvi_code}");
        }

        [TestMethod]
        public void SetCommodityFamily_GivenEffectiveDate_EffectiveDateMapped()
        {
            CommodityFamily family = new CommodityFamily()
            {
                EffectiveDate = new DateTime(2019,4,2)
            };
            var entity = new nvi_family();

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetCommodityFamily(family, entity);

            Assert.IsTrue(updatedEntity.nvi_effectivedate == family.EffectiveDate, $"Expected: {family.EffectiveDate} Got: {updatedEntity.nvi_effectivedate}");
        }

        [TestMethod]
        public void SetCommodityFamily_GivenFamilyId_FamilyIdMapped()
        {
            CommodityFamily family = new CommodityFamily()
            {
                FamilyId = "5456"
            };
            var entity = new nvi_family();

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetCommodityFamily(family, entity);

            Assert.IsTrue(updatedEntity.nvi_commodityfamilyid == family.FamilyId, $"Expected: {family.FamilyId} Got: {updatedEntity.nvi_commodityfamilyid}");
        }

        [TestMethod]
        public void SetCommodityFamily_GivenIsActive_IsActiveMapped()
        {
            CommodityFamily family = new CommodityFamily()
            {
                IsActive = true
            };
            var entity = new nvi_family();

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetCommodityFamily(family, entity);

            Assert.IsTrue(updatedEntity.nvi_Isactive == family.IsActive, $"Expected: {family.IsActive} Got: {updatedEntity.nvi_Isactive}");
        }


        [TestMethod]
        public void SetCommodityFamily_GivenSegmentId_SegmentIdMapped()
        {
            CommodityFamily family = new CommodityFamily()
            {
                SegmentId = 64484
            };
            var entity = new nvi_family();

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetCommodityFamily(family, entity);

            Assert.IsTrue(updatedEntity.nvi_segmentid == family.SegmentId.ToString(), $"Expected: {family.SegmentId} Got: {updatedEntity.nvi_segmentid}");
        }

        [TestMethod]
        public void SetCommodityFamily_GivenSegmentReferenceId_SegmentReferenceIdMapped()
        {
            CommodityFamily family = new CommodityFamily();

            var entity = new nvi_family();

            var repo = new FamilyRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var segmentReference = new EntityReference(nvi_segment.EntityLogicalName, Guid.NewGuid());

            var updatedEntity = repo.SetCommodityFamily(family, 0,0);

            Assert.IsTrue(updatedEntity.nvi_mdsegmentId == segmentReference, $"Expected: {segmentReference} Got: {updatedEntity.nvi_mdsegmentId}");
        }

    }
}
