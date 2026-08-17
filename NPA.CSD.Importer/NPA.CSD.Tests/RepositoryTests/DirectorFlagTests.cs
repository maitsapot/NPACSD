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
    public class DirectorFlagTests
    {
        public DirectorFlagTests()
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
        public void SetSupplierDirectFlagInformation_GivenEmptySupplierDirectFlag_NoErrorThrown()
        {
            SupplierDirectFlag directorFlag = new SupplierDirectFlag();
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(directorFlag, 0,0);


        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorId_DirectorIdMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorId = "1343421"
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_directorflagId != null, $"Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorsSupplierFlagDescription_DirectorsSupplierFlagDescriptionMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorsSupplierFlagDescription = "dafsd"
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflagdescription == CSDDirector.DirectorsSupplierFlagDescription, $"Expected: {CSDDirector.DirectorsSupplierFlagDescription} Got: {updatedEntity.nvi_directorsupplierflagdescription}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorSupplierFlagLastVerificationDate_DirectorSupplierFlagLastVerificationDateMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorSupplierFlagLastVerificationDate = new DateTime(2018,11,12)
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflaglastverificationdate == CSDDirector.DirectorSupplierFlagLastVerificationDate, $"Expected: {CSDDirector.DirectorSupplierFlagLastVerificationDate} Got: {updatedEntity.nvi_directorsupplierflaglastverificationdate}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorSupplierFlagTypeDPSA_DirectorSupplierFlagTypeMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorSupplierFlagType = "DPSA"
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);
            var expected = 1;

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflagtype.Value == expected, $"Expected: {expected} Got: {updatedEntity.nvi_directorsupplierflagtype.Value}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorSupplierFlagTypeRestricted_DirectorSupplierFlagTypeMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorSupplierFlagType = "Restricted"
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);
            var expected = 2;

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflagtype.Value == expected, $"Expected: {expected} Got: {updatedEntity.nvi_directorsupplierflagtype.Value}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorSupplierFlagTypeDHA_DirectorSupplierFlagTypeMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorSupplierFlagType = "DHA"
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);
            var expected = 3;

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflagtype.Value == expected, $"Expected: {expected} Got: {updatedEntity.nvi_directorsupplierflagtype.Value}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_NotGivenDirectorSupplierFlagType_DirectorSupplierFlagTypeNotMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflagtype == null, $"Expected: null Got: {updatedEntity.nvi_directorsupplierflagtype}");
        }

        [TestMethod]
        public void SetSupplierDirectorFlagInformation_GivenDirectorSupplierFlagValue_DirectorSupplierFlagValueMapped()
        {
            SupplierDirectFlag CSDDirector = new SupplierDirectFlag()
            {
                DirectorSupplierFlagValue = true
            };
            var entity = new nvi_supplierdirectorflag();

            var repo = new DirectorFlagRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierDirectorFlagInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_directorsupplierflagvalue == CSDDirector.DirectorSupplierFlagValue, $"Expected: {CSDDirector.DirectorSupplierFlagValue} Got: {updatedEntity.nvi_directorsupplierflagvalue}");
        }


    }
}
