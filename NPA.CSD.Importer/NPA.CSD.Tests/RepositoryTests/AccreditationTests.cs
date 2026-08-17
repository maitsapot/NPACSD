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
    public class AccreditationTests
    {
        public AccreditationTests()
        {
            accreditation = new SupplierAccreditation()
            {
                SupplierAccreditationID = 42,
                AccreditationID = "2",
                LastDateModified = new DateTime(2019, 05, 10)
            };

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
        public void CheckIfSupplierAccreditationExist_GivenEmptyString_AccreditationNotFound()
        {
            Mock<IAccreditationRepository> mockRepo = new Mock<IAccreditationRepository>();

            string name = "3";

            mockRepo.Setup(m =>
            m.CheckIfSupplierAccreditationsExistInCRM(It.IsAny<string>())
            ).Returns(
                (string accreditationName) =>
                {
                    return new List<Bindings.nvi_accreditation>();
                });

            IAccreditationRepository repo = mockRepo.Object;

            List<Bindings.nvi_accreditation> accredidations = repo.CheckIfSupplierAccreditationsExistInCRM(name);

            Assert.IsTrue(accredidations.Count == 0);
        }
        

        [TestMethod]
        public void SetSupplierAccreditation_GivenEmptyaccreditation_accreditationNameIsEmptyString()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation();
            

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(string.IsNullOrEmpty(mappedEntity.nvi_name));
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenaccreditationDescription_accreditationNameMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                AccreditationID = 3.ToString(),
                Description = "accreditation description"
            };


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(mappedEntity.nvi_name.Equals(accreditation.Description));
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenEmptyaccreditation_accreditationCodeIsEmptyString()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(mappedEntity["nvi_accreditationnumber"].ToString() == string.Empty);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenaccreditationCode_accreditationCodeMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                AccreditationNumber = "Test123"
            };


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0); 

            Assert.IsTrue(mappedEntity["nvi_accreditationnumber"].ToString() == accreditation.AccreditationNumber);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenEmptyAccreditation_accreditationIdIsEmptyString()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                AccreditationID = "0"
            };


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(string.IsNullOrEmpty(mappedEntity["nvi_accreditationidnumber"] as string));
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenaccreditationId_accreditationIdMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                SupplierAccreditationID = 42,
                AccreditationID = "42"
            };


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(mappedEntity["nvi_accreditationidnumber"].ToString() == "42");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenEmptyaccreditation_accreditationActiveIsFalse()
        {


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(((bool?)mappedEntity["nvi_isactive"])  == false);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenaccreditationActiveTrue_accreditationActiveTrueMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                IsActive = true
            };


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(bool.Parse(mappedEntity["nvi_isactive"].ToString()) == accreditation.IsActive);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenaccreditationActiveFalse_accreditationActiveFalseMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                IsActive = false
            };


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(bool.Parse(mappedEntity["nvi_isactive"].ToString()) == accreditation.IsActive);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenEmptyaccreditation_accreditationLastModifiedIsNull()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation();


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(mappedEntity["nvi_lastdatemodified"] == null);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenaccreditationLastModified_accreditationLastModifiedMapped()
        {


            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var accreditationEntity = new Bindings.nvi_accreditation();

            var mappedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(DateTime.Parse(mappedEntity["nvi_lastdatemodified"].ToString()) == accreditation.LastDateModified);
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenAccreditationID_AccreditationIDMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                AccreditationID = "4"
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_AccreditationIDNumber == int.Parse(accreditation.AccreditationID), $"Expected: {accreditation.AccreditationID} Got: {updatedEntity.nvi_AccreditationIDNumber}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenAccreditationNumber_AccreditationNumberMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                AccreditationNumber = "324234"
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_AccreditationNumber == accreditation.AccreditationNumber, $"Expected: {accreditation.AccreditationNumber} Got: {updatedEntity.nvi_AccreditationNumber}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenCreatedDate_CreatedDateMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                CreatedDate = new DateTime(2015,3,8)
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_Createddate == accreditation.CreatedDate, $"Expected: {accreditation.CreatedDate} Got: {updatedEntity.nvi_Createddate}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenDescription_DescriptionMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                Description = "dafsdsafsda fdsa ffasd"
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_Description == accreditation.Description, $"Expected: {accreditation.Description} Got: {updatedEntity.nvi_Description}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenEditDate_EditDateMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                EditDate = new DateTime(2014,5,3)
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_EditDate == accreditation.EditDate, $"Expected: {accreditation.EditDate} Got: {updatedEntity.nvi_EditDate}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenExpiryDate_ExpiryDateMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                ExpiryDate = new DateTime(2019,11,12)
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_ExpiryDate == accreditation.ExpiryDate, $"Expected: {accreditation.ExpiryDate} Got: {updatedEntity.nvi_ExpiryDate}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenIsActiveTrue_IsActiveTrueMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                IsActive = true
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == accreditation.IsActive, $"Expected: {accreditation.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenIsActiveFalse_IsActiveFalseMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                IsActive = false
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == accreditation.IsActive, $"Expected: {accreditation.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenIsVerifiedTrue_IsVerifiedTrueMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                IsVerified = true
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsVerified == accreditation.IsVerified, $"Expected: {accreditation.IsVerified} Got: {updatedEntity.nvi_IsVerified}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenIsVerifiedFalse_IsVerifiedFalseMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                IsVerified = false
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsVerified == accreditation.IsVerified, $"Expected: {accreditation.IsVerified} Got: {updatedEntity.nvi_IsVerified}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                LastDateModified = new DateTime(2018,6,5)
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified == accreditation.LastDateModified, $"Expected: {accreditation.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenLastVerificationDate_LastVerificationDateMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                LastVerificationDate = new DateTime(2014,5,2).ToString()
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_LastVerificationDate == accreditation.LastVerificationDate, $"Expected: {accreditation.LastVerificationDate} Got: {updatedEntity.nvi_LastVerificationDate}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenRegistrationDate_RegistrationDateMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                RegistrationDate = new DateTime(2014, 5, 2)
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_RegistrationDate == accreditation.RegistrationDate, $"Expected: {accreditation.RegistrationDate} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenStatusCode_StatusCodeMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                StatusCode = "12"
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_StatusCode == int.Parse(accreditation.StatusCode), $"Expected: {accreditation.StatusCode} Got: {updatedEntity.nvi_StatusCode}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenSupplierAccreditationID_SupplierAccreditationIDMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                AccreditationID = 456564.ToString()
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_AccreditationIDNumber.ToString() == accreditation.AccreditationID, $"Expected: {accreditation.AccreditationID} Got: {updatedEntity.nvi_AccreditationIDNumber}");
        }

        [TestMethod]
        public void SetSupplierAccreditation_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            SupplierAccreditation accreditation = new SupplierAccreditation()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new nvi_accreditation();

            var repo = new AccreditationRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAccreditationInfo(accreditation,0,0);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == accreditation.UniqueRegistrationReferenceNumber, $"Expected: {accreditation.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }

    }
}
