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
    public class ContactTests
    {
        public ContactTests()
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
        public void SetupSupplierIdentificationEntity_GivenEmptySupplierContact_NoErrorThrown()
        {
            SupplierContact contact = new SupplierContact();
            var entity = new Contact();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);


        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenContactId_ContactIdMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                ContactId = "4654"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_CSDContactID == contact.ContactId, $"Expected: {contact.ContactId} Got: {updatedEntity.nvi_ContactID}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenContactIdName_ContactIdNameMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                ContactIdName = "dafda"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_contactidname == contact.ContactIdName, $"Expected: {contact.ContactIdName} Got: {updatedEntity.nvi_contactidname}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenDoNotEmail_DoNotEmailMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                DoNotEmail = true
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.DoNotEMail == contact.DoNotEmail, $"Expected: {contact.DoNotEmail} Got: {updatedEntity.DoNotEMail}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenDoNotFax_DoNotFaxMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                DoNotFax = true
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.DoNotFax == contact.DoNotFax, $"Expected: {contact.DoNotFax} Got: {updatedEntity.DoNotFax}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenDoNotPhone_DoNotPhoneMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                DoNotPhone = true
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.DoNotPhone == contact.DoNotPhone, $"Expected: {contact.DoNotPhone} Got: {updatedEntity.DoNotPhone}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenEmailAddress1_EmailAddress1Mapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                EmailAddress1 = "test@mail.com"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.EMailAddress1 == contact.EmailAddress1, $"Expected: {contact.EmailAddress1} Got: {updatedEntity.EMailAddress1}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenFax_FaxMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                Fax = "0115551234"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.Fax == contact.Fax, $"Expected: {contact.Fax} Got: {updatedEntity.Fax}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenFirstName_FirstNameMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                FirstName = "Joe"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.FirstName == contact.FirstName, $"Expected: {contact.FirstName} Got: {updatedEntity.FirstName}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenForeignIdNumber_ForeignIdNumberMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                ForeignIdNumber = 4644566
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ForeignIDNumber == contact.ForeignIdNumber, $"Expected: {contact.ForeignIdNumber} Got: {updatedEntity.nvi_ForeignIDNumber}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenForeignPassportNumber_ForeignPassportNumberMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                ForeignPassportNumber = "4864541565"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_ForeignPassportNumber == contact.ForeignPassportNumber, $"Expected: {contact.ForeignPassportNumber} Got: {updatedEntity.nvi_ForeignPassportNumber}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenIdentificationNumber_IdentificationNumberMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                IdentificationNumber = "64646"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_identificationnumber == contact.IdentificationNumber, $"Expected: {contact.IdentificationNumber} Got: {updatedEntity.nvi_identificationnumber}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenIdentificationTypeId_IdentificationTypeIdMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                IdentificationTypeId = 33
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_identificationtypeId != null, $"Expected: {contact.IdentificationTypeId} Got: {updatedEntity.nvi_identificationtypeId}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenIsPreferred_IsPreferredMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                IsPreferred = true
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_IsPreferred == contact.IsPreferred, $"Expected: {contact.IsPreferred} Got: {updatedEntity.nvi_IsPreferred}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                LastDateModified = new DateTime(2018,4,1)
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_lastdatedmodified == contact.LastDateModified, $"Expected: {contact.LastDateModified} Got: {updatedEntity.nvi_lastdatedmodified}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenLastName_LastNameMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                LastName = "Soap"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.LastName == contact.LastName, $"Expected: {contact.LastName} Got: {updatedEntity.LastName}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenMobilePhone_MobilePhoneMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                MobilePhone = "0835551234"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.MobilePhone == contact.MobilePhone, $"Expected: {contact.MobilePhone} Got: {updatedEntity.MobilePhone}");
        }


        [TestMethod]
        public void SetsuppliercontactInformation_GivenSAIdNumber_SAIdNumberMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                SAIdNumber = "0123456789123"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_SAIDNumber == contact.SAIdNumber, $"Expected: {contact.SAIdNumber} Got: {updatedEntity.nvi_SAIDNumber}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenSupplierContactId_SupplierContactIdMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                SupplierContactId = 84645
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_suppliercontactid == contact.SupplierContactId, $"Expected: {contact.SupplierContactId} Got: {updatedEntity.nvi_suppliercontactid}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenTelephone1_Telephone1Mapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                Telephone1 = "0115551234"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.Telephone1 == contact.Telephone1, $"Expected: {contact.Telephone1} Got: {updatedEntity.Telephone1}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == contact.UniqueRegistrationReferenceNumber, $"Expected: {contact.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenWebsiteUrl_WebsiteUrlMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                WebsiteUrl = "www.google.com"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.WebSiteUrl == contact.WebsiteUrl, $"Expected: {contact.WebsiteUrl} Got: {updatedEntity.WebSiteUrl}");
        }

        [TestMethod]
        public void SetsuppliercontactInformation_GivenWorkPermitNumber_WorkPermitNumberMapped()
        {
            SupplierContact contact = new SupplierContact()
            {
                WorkPermitNumber = "daffds"
            };
            var entity = new Contact();

            var repo = new ContactRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetsuppliercontactInformation(contact, 0,0);

            Assert.IsTrue(updatedEntity.nvi_WorkPermitNumber == contact.WorkPermitNumber, $"Expected: {contact.WorkPermitNumber} Got: {updatedEntity.nvi_WorkPermitNumber}");
        }

    }
}
