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
    public class OwnershipTests
    {
        public OwnershipTests()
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
        public void SetSupplierOwnershipNonNaturals_GivenEmptyOwnership_NoErrorThrown()
        {
            Ownership supplierOwnership = new Ownership();
            var entity = new nvi_ownershipnonnaturals();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);


        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenCreatedDate_CreatedDateMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                CreatedDate = new DateTime(2012,5,1)
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_CreatedDate == supplierOwnership.CreatedDate, $"Expected: {supplierOwnership.CreatedDate} Got: {updatedEntity.nvi_CreatedDate}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenEditDate_EditDateMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                EditDate = new DateTime(2012, 5, 1)
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_EditDate == supplierOwnership.EditDate, $"Expected: {supplierOwnership.EditDate} Got: {updatedEntity.nvi_EditDate}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenIsActive_IsActiveMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                IsActive = true
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == supplierOwnership.IsActive, $"Expected: {supplierOwnership.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenLastDateModified_LastDateModifiedMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                LastDateModified = new DateTime(2018,4,5)
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified == supplierOwnership.LastDateModified, $"Expected: {supplierOwnership.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenLegalName_LegalNameMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                LegalName = "asdffasd"
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_LegalName == supplierOwnership.LegalName, $"Expected: {supplierOwnership.LegalName} Got: {updatedEntity.nvi_LegalName}");
        }


        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenOwnershipNonNaturalId_OwnershipNonNaturalIdMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                OwnershipNonNaturalId = 4564
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_OwnershipNonNaturalID == supplierOwnership.OwnershipNonNaturalId, $"Expected: {supplierOwnership.OwnershipNonNaturalId} Got: {updatedEntity.nvi_OwnershipNonNaturalID}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenShareInterestPercentage_ShareInterestPercentageMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                ShareInterestPercentage = 45m
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ShareInterestPercentage == supplierOwnership.ShareInterestPercentage, $"Expected: {supplierOwnership.ShareInterestPercentage} Got: {updatedEntity.nvi_ShareInterestPercentage}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenSupplierNumber_SupplierNumberMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                SupplierNumber = "4864"
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_SupplierNumber == supplierOwnership.SupplierNumber, $"Expected: {supplierOwnership.SupplierNumber} Got: {updatedEntity.nvi_SupplierNumber}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenTradingName_TradingNameMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                TradingName = "dsafsadfd"
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_TradingName == supplierOwnership.TradingName, $"Expected: {supplierOwnership.TradingName} Got: {updatedEntity.nvi_TradingName}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenUniqueRegistrationReferenceNumber_SupplierIdMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_supplierId != null, $"Got: {updatedEntity.nvi_supplierId}");
        }

        [TestMethod]
        public void SetSupplierOwnershipNonNaturals_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            Ownership supplierOwnership = new Ownership()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new nvi_ownershipnonnaturals();

            var repo = new OwnershipRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierOwnershipNonNaturals(supplierOwnership, 0,0);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == supplierOwnership.UniqueRegistrationReferenceNumber, $"Expected: {supplierOwnership.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }

    }
}
