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
    public class DirectorTests
    {
        public DirectorTests()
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
        public void SetDirectorInformation_GivenEmptySupplierDirector_NoErrorThrown()
        {
            SupplierDirector director = new SupplierDirector();
            var entity = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(director, 0,0);


        }

        [TestMethod]
        public void SetDirectorInformation_GivenAppointmentDate_AppointmentDateMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                AppointmentDate = new DateTime(2017,4,2)
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_AppointmentDate == CSDDirector.AppointmentDate, $"Expected: {CSDDirector.AppointmentDate} Got: {updatedEntity.nvi_AppointmentDate}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenCellphoneNumber_CellphoneNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                CellphoneNumber = "0835551234"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_CellphoneNumber == CSDDirector.CellphoneNumber, $"Expected: {CSDDirector.CellphoneNumber} Got: {updatedEntity.nvi_CellphoneNumber}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenCountryTypeCodeID_CountryTypeCodeIDMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                CountryTypeCodeID = "123"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_countrytypecodeId != null, $"Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenDirectorId_DirectorIdMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                DirectorId = 465464
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_DirectorID == CSDDirector.DirectorId, $"Expected: {CSDDirector.DirectorId} Got: {updatedEntity.nvi_DirectorID}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenDirectorStatusTypeCodeId_DirectorStatusTypeCodeIdMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                DirectorStatusTypeCodeId = "23412"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_directorstatustypecodeId != null, $"Got: {updatedEntity.nvi_directorstatustypecodeId}");
        }


        [TestMethod]
        public void SetDirectorInformation_GivenEmail_EmailMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                Email = "test@mail.com"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_Email == CSDDirector.Email, $"Expected: {CSDDirector.Email} Got: {updatedEntity.nvi_Email}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenEthnicGroupCode_EthnicGroupCodeMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                EthnicGroupCode = "B"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ethnicgroupcodeo != null, $"Expected: {CSDDirector.EthnicGroupCode} Got: {updatedEntity.nvi_ethnicgroupcodeo}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenForeignIdNumber_ForeignIdNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                ForeignIdNumber = "46454"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ForeignIDNumber == CSDDirector.ForeignIdNumber, $"Expected: {CSDDirector.ForeignIdNumber} Got: {updatedEntity.nvi_ForeignIDNumber}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenForeignPassportNumber_ForeignPassportNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                ForeignPassportNumber = "6846543"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ForeignPassportNumber == int.Parse(CSDDirector.ForeignPassportNumber), $"Expected: {CSDDirector.ForeignPassportNumber} Got: {updatedEntity.nvi_ForeignPassportNumber}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenFirstAndLastName_FullNameMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                Name = "Joe",
                Surname = "Soap"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);
            var expected = $"{CSDDirector.Name} {CSDDirector.Surname}";

            Assert.IsTrue(updatedEntity.new_FullName == expected, $"Expected: {expected} Got: {updatedEntity.new_FullName}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenGenderFemale_GenderMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                Gender = "F"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_gender == true, $"Expected: {CSDDirector.Gender} Got: {updatedEntity.nvi_gender}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenGenderMale_GenderMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                Gender = "M"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_gender == false, $"Expected: {CSDDirector.Gender} Got: {updatedEntity.nvi_gender}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenIdentityNumber_IdentityNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                IdentityNumber = "486645463"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.new_IdentityNumber == CSDDirector.IdentityNumber, $"Expected: {CSDDirector.IdentityNumber} Got: {updatedEntity.new_IdentityNumber}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenIdTypeCodeId_IdTypeCodeIdMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                IdTypeCodeId = "44"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_idtypecodeId != null, $" Got: {updatedEntity.nvi_idtypecodeId}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenImportDate_ImportDateMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                ImportDate = new DateTime(2018,5,11)
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.new_ImportDate == CSDDirector.ImportDate.ToString(), $"Expected: {CSDDirector.ImportDate} Got: {updatedEntity.new_ImportDate}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenIntials_IntialsMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                Name = "Joe"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);
            var expected = CSDDirector.Name[0].ToString();

            Assert.IsTrue(updatedEntity.new_Initials == expected, $"Expected: {expected} Got: {updatedEntity.new_Initials}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenIsActive_IsActiveMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                IsActive = true
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == CSDDirector.IsActive, $"Expected: {CSDDirector.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenIsOwner_IsOwnerMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                IsOwner = true
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_IsOwner == CSDDirector.IsOwner, $"Expected: {CSDDirector.IsOwner} Got: {updatedEntity.nvi_IsOwner}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                LastDateModified = new DateTime(2019,2,1)
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified == CSDDirector.LastDateModified, $"Expected: {CSDDirector.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenLastVerificationDate_LastVerificationDateMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                LastVerificationDate = new DateTime(2019, 2, 1)
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_LastVerificationDate == CSDDirector.LastVerificationDate, $"Expected: {CSDDirector.LastVerificationDate} Got: {updatedEntity.nvi_LastVerificationDate}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenOwnershipPercentage_OwnershipPercentageMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                OwnershipPercentage = "51"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_OwnershipPercentage == CSDDirector.OwnershipPercentage, $"Expected: {CSDDirector.OwnershipPercentage} Got: {updatedEntity.nvi_OwnershipPercentage}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenPassportNumber_PassportNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                PassportNumber = "34254234"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.new_PassportNumber == CSDDirector.PassportNumber, $"Expected: {CSDDirector.PassportNumber} Got: {updatedEntity.new_PassportNumber}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenSuplierFlagValue_SuplierFlagValueMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                SuplierFlagValue = true
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagvalue == CSDDirector.SuplierFlagValue, $"Expected: {CSDDirector.SuplierFlagValue} Got: {updatedEntity.nvi_SupplierFlagvalue}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenSupplierDirectorCode_SupplierDirectorCodeMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                SupplierDirectorCode = "456"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_supplierdirectorcode == CSDDirector.SupplierDirectorCode, $"Expected: {CSDDirector.SupplierDirectorCode} Got: {updatedEntity.nvi_supplierdirectorcode}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenSupplierFlagDescription_SupplierFlagDescriptionMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                SupplierFlagDescription = "asdfsadfasd"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagDescription == CSDDirector.SupplierFlagDescription, $"Expected: {CSDDirector.SupplierFlagDescription} Got: {updatedEntity.nvi_SupplierFlagDescription}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenSupplierFlagType_SupplierFlagTypeMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                SupplierFlagType = "dswafdsa"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagType == CSDDirector.SupplierFlagType, $"Expected: {CSDDirector.SupplierFlagType} Got: {updatedEntity.nvi_SupplierFlagType}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenSurname_SurnameMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                Surname = "Soap"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.new_Surname == CSDDirector.Surname, $"Expected: {CSDDirector.Surname} Got: {updatedEntity.new_Surname}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_uniqueRegistrationreferencenumber == CSDDirector.UniqueRegistrationReferenceNumber, $"Expected: {CSDDirector.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueRegistrationreferencenumber}");
        }

        [TestMethod]
        public void SetDirectorInformation_GivenWorkPermitNumber_WorkPermitNumberMapped()
        {
            SupplierDirector CSDDirector = new SupplierDirector()
            {
                WorkPermitNumber = "7694864"
            };
            var director = new new_director();

            var repo = new DirectorRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetDirectorInformation(CSDDirector, 0,0);

            Assert.IsTrue(updatedEntity.nvi_WorkPermitNumber == CSDDirector.WorkPermitNumber, $"Expected: {CSDDirector.WorkPermitNumber} Got: {updatedEntity.nvi_WorkPermitNumber}");
        }

    }
}
