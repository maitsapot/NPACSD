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
    [TestClass]
    public class SegmentTests
    {
        public SegmentTests()
        {

            orgService = MockCrmService.Create();
        }

        IOrganizationService orgService;
        private TestContext testContextInstance;
        SupplierAccreditation accreditation;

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
        public void CheckIfCommoditySegmentExist_GivenExistingName_CommodityFound()
        {
            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var name = "I Exist";

            List<nvi_segment> segments = repo.CheckIfCommoditySegmentExist(name);

            Assert.IsTrue(segments.Count > 0);
        }

        [TestMethod]
        public void CheckIfCommoditySegmentExist_GivenEmptyString_CommodityNotFound()
        {
            var name = string.Empty;

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            List<nvi_segment> segments = repo.CheckIfCommoditySegmentExist(name);

            Assert.IsTrue(segments.Count == 0);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenEmptySegment_NoExceptionThrown()
        {
            CommoditySegment segment = new CommoditySegment();

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var mappedEntity = repo.SetCommoditySegment(segment, 0,0);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenEmptySegment_SegmentNameIsEmptyString()
        {
            CommoditySegment segment = new CommoditySegment();

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var mappedEntity = repo.SetCommoditySegment(segment, 0,0);

            Assert.IsTrue(string.IsNullOrEmpty(mappedEntity.nvi_name));
        }

        [TestMethod]
        public void SetCommoditySegment_GivenSegmentName_SegmentNameMapped()
        {
            CommoditySegment segment = new CommoditySegment()
            {
                Name = "Segment Name"
            };

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var mappedEntity = repo.SetCommoditySegment(segment, 0,0);

            Assert.IsTrue(mappedEntity.nvi_name == segment.Name);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenEmptySegment_SegmentCodeIsEmptyString()
        {
            CommoditySegment segment = new CommoditySegment();



            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var crmSegment = new nvi_segment();

            var mappedEntity = repo.SetCommoditySegment(segment,0 ,0);

            Assert.IsTrue(string.IsNullOrEmpty(mappedEntity.nvi_code));
        }

        [TestMethod]
        public void SetCommoditySegment_GivenSegmentCode_SegmentCodeMapped()
        {
            CommoditySegment segment = new CommoditySegment()
            {
                Code = "Test123"
            };

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            
            

            var repo = new SegmentRepository(orgService, new ImportConfiguration());

            var mappedEntity = repo.SetCommoditySegment(segment, 0,0);

            Assert.IsTrue(mappedEntity.nvi_code == segment.Code);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenEmptySegment_SegmentIdIsEmptyString()
        {
            CommoditySegment segment = new CommoditySegment();

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var mappedEntity = repo.SetCommoditySegment(segment, 0,0);

            Assert.IsTrue(mappedEntity.nvi_commoditysegmentid == null);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenSegmentId_SegmentIdMapped()
        {
            CommoditySegment segment = new CommoditySegment()
            {
                CommoditySegmentID = 42
            };

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var mappedEntity = repo.SetCommoditySegment(segment, 0,0);

            Assert.IsTrue(mappedEntity.nvi_commoditysegmentid == "42");
        }

        [TestMethod]
        public void SetCommoditySegment_GivenEmptySegment_SegmentActiveIsNull()
        {
            CommoditySegment segment = new CommoditySegment();

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var crmSegment = new nvi_segment();

            var mappedEntity = repo.SetCommoditySegment(segment,0 ,0);

            Assert.IsTrue(mappedEntity.nvi_isactive == null);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenSegmentActiveTrue_SegmentActiveTrueMapped()
        {
            CommoditySegment segment = new CommoditySegment()
            {
                IsActive = true
            };

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var crmSegment = new nvi_segment();

            var mappedEntity = repo.SetCommoditySegment(segment,0 ,0);

            Assert.IsTrue(mappedEntity.nvi_isactive == segment.IsActive);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenSegmentActiveFalse_SegmentActiveFalseMapped()
        {
            CommoditySegment segment = new CommoditySegment()
            {
                IsActive = false
            };

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var crmSegment = new nvi_segment();

            var mappedEntity = repo.SetCommoditySegment(segment,0 ,0);

            Assert.IsTrue(mappedEntity.nvi_isactive == segment.IsActive);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenEmptySegment_SegmentEffectiveDateIsNull()
        {
            CommoditySegment segment = new CommoditySegment();

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var crmSegment = new nvi_segment();

            var mappedEntity = repo.SetCommoditySegment(segment,0 ,0);

            Assert.IsTrue(mappedEntity.nvi_effectivedate == null);
        }

        [TestMethod]
        public void SetCommoditySegment_GivenSegmentEffectiveDate_SegmentEffectiveDateMapped()
        {
            CommoditySegment segment = new CommoditySegment()
            {
                EffectiveDate = new DateTime(2019,05,10)
            };

            var repo = new SegmentRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var crmSegment = new nvi_segment();

            var mappedEntity = repo.SetCommoditySegment(segment,0 ,0);

            Assert.IsTrue(mappedEntity.nvi_effectivedate == segment.EffectiveDate);
        }

    }
}
