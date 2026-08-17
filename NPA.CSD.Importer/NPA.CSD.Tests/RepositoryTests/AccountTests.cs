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
    public class AccountTests
    {
        public AccountTests()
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
        public void CheckIfSupplierIdentificationExists_GivenExistingName_CommodityFound()
        {
            var name = "I Exist";

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            List<Account> segments = repo.CheckIfSupplierIdentificationExists(name);

            Assert.IsTrue(segments.Count > 0);
        }

        #region EmptyMapping
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenEmptySupplierAccount_NoErrorThrown()
        {
            SupplierAccount supplierAccount = new SupplierAccount();
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);


        } 
        #endregion

        #region BbbeeCertificateNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBbbeeCertificateNumber_BbbeeCertificateNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BbbeeCertificateNumber = "1234"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_BBBEECertificateNumber == supplierAccount.BbbeeCertificateNumber, $"Expected: {supplierAccount.BbbeeCertificateNumber} Got: {updatedEntity.new_BBBEECertificateNumber}");
        } 
        #endregion

        #region BbbeeCertificateType
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBbbeeCertificateType_BbbeeCertificateTypeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BbbeeCertificateType = "1"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_CertificateTypeCode == int.Parse(supplierAccount.BbbeeCertificateType), $"Expected: {supplierAccount.BbbeeCertificateType} Got: {updatedEntity.nvi_CertificateTypeCode}");
        } 
        #endregion

        #region BbbeeExpireyDate
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBbbeeCertificateExpiryDate_BbbeeCertificateExpiryDateMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BbbeeExpireyDate = new DateTime(2018, 04, 20)
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_BBBEEExpireyDate == supplierAccount.BbbeeExpireyDate, $"Expected: {supplierAccount.BbbeeExpireyDate} Got: {updatedEntity.new_BBBEEExpireyDate}");
        } 
        #endregion

        #region BbbeeIssueDate
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBbbeeCertificateIssueDate_BbbeeCertificateIssueDateMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BbbeeIssueDate = new DateTime(2018, 04, 20)
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_BBBEEIssueDate == supplierAccount.BbbeeIssueDate, $"Expected: {supplierAccount.BbbeeIssueDate} Got: {updatedEntity.new_BBBEEExpireyDate}");
        }
        #endregion

        #region BlackOwnership
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBlackOwnership_BlackOwnershipMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BlackOwnership = 42m
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_BlackOwnership.Value == supplierAccount.BlackOwnership, $"Expected: {supplierAccount.BlackOwnership} Got: {updatedEntity.nvi_BlackOwnership.Value}");
        }
            #endregion

        #region BlackWomanOwnership
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBlackWomanOwnership_BlackWomanOwnershipMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BlackWomanOwnership = 42m
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_BlackWomanOwnership.Value == supplierAccount.BlackWomanOwnership, $"Expected: {supplierAccount.BlackWomanOwnership} Got: {updatedEntity.nvi_BlackWomanOwnership.Value}");
        } 
        #endregion

        #region BusinessStatusCodeId
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenBusinessStatusCodeId_BusinessStatusCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                BusinessStatusCodeId = "33"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_businessstatuscodeId.Id != null);
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenEmptyBusinessStatusCodeId_BusinessStatusCodeNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_businessstatuscodeId == null);
        } 
        #endregion

        #region CertificateSignDate
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenCertificateSignDate_CertificateSignDateMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                CertificateSignDate = new DateTime(2018, 06, 05).ToString()
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_CertificateSignDate == supplierAccount.CertificateSignDate, $"Expected: {supplierAccount.CertificateSignDate} Got: {updatedEntity.nvi_CertificateSignDate}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenCertificateSignDate_CertificateSignDateNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_CertificateSignDate));
        } 
        #endregion

        #region CertificateSignedBy
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenCertificateSignedBy_CertificateSignedByMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                CertificateSignedBy = "Joe"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_CertificateSignedBy == supplierAccount.CertificateSignedBy, $"Expected: {supplierAccount.CertificateSignedBy} Got: {updatedEntity.nvi_CertificateSignedBy}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenCertificateSignedBy_CertificateSignedByNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_CertificateSignedBy));
        } 
        #endregion

        #region ContactId
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenContactId_ContactIdMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                ContactId = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_contactid == supplierAccount.ContactId, $"Expected: {supplierAccount.ContactId} Got: {updatedEntity.nvi_contactid}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenContactId_ContactIdNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_contactid));
        } 
        #endregion

        #region CountryOfOriginCodeId
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenCountryOfOriginCodeId_CountryOfOriginCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                CountryOfOriginCodeId = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_countryoforigincodeId.Id != null);
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenCountryOfOriginCodeId_CountryOfOriginCodeNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_contactid));
        } 
        #endregion

        #region CSDSupplierNr
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenCSDSupplierNr_CSDSupplierNrMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                CSDSupplierNr = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_CSDSupplierNr == supplierAccount.CSDSupplierNr, $"Expected: {supplierAccount.CSDSupplierNr} Got: {updatedEntity.new_CSDSupplierNr}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenCSDSupplierNr_CSDSupplierNrNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.new_CSDSupplierNr));
        } 
        #endregion

        #region ForeignTrustRegistrationNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenForeignTrustRegistrationNumber_ForeignTrustRegistrationNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                ForeignTrustRegistrationNumber = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_foreigntrustregistrationnumber == supplierAccount.ForeignTrustRegistrationNumber, $"Expected: {supplierAccount.ForeignTrustRegistrationNumber} Got: {updatedEntity.nvi_foreigntrustregistrationnumber}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenForeignTrustRegistrationNumber_ForeignTrustRegistrationNumberNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_foreigntrustregistrationnumber));
        }
            #endregion

        #region GovernmentTypeCodeId
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenGovernmentTypeCodeId_GovernmentTypeCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                GovernmentTypeCodeId = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_governmenttypecodeId.Id != null);
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenGovernmentTypeCodeId_NotGovernmentTypeCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_governmenttypecodeId == null); ;
        } 
        #endregion

        #region IdNumberNew
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIdNumberNew_IdNumberNewMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IdNumberNew = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_IDNumberNew == supplierAccount.IdNumberNew, $"Expected: {supplierAccount.IdNumberNew} Got: {updatedEntity.new_IDNumberNew}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIdNumberNew_IdNumberNewNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_governmenttypecodeId == null); ;
        } 
        #endregion

        #region IdTypeCodeId
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIdTypeCodeId_IdTypeCodeIdMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IdTypeCodeId = "123456789"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_idtypecodeId.Id != null);
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIdTypeCodeId_IdTypeCodeIdNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_idtypecodeId == null);
        } 
        #endregion

        #region InactiveDate
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenInactiveDate_InactiveDateMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                InactiveDate = new DateTime(2019, 04, 20)
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierInactiveDate == supplierAccount.InactiveDate, $"Expected: {supplierAccount.InactiveDate.ToString()} Got: {updatedEntity.nvi_SupplierInactiveDate.ToString()}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenInactiveDate_InactiveDateNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierInactiveDate == null);
        } 
        #endregion

        #region InactiveReason
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenInactiveReason_InactiveReasonMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                InactiveReason = "Because"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierInactiveReason == supplierAccount.InactiveReason, $"Expected: {supplierAccount.InactiveReason} Got: {updatedEntity.nvi_SupplierInactiveReason}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenInactiveReason_InactiveReasonNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_SupplierInactiveReason));
        } 
        #endregion

        #region IncomeTaxNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIncomeTaxNumber_IncomeTaxNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IncomeTaxNumber = "464465231"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IncomeTaxNumber == supplierAccount.IncomeTaxNumber, $"Expected: {supplierAccount.IncomeTaxNumber} Got: {updatedEntity.nvi_IncomeTaxNumber}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIncomeTaxNumber_IncomeTaxNumberNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(string.IsNullOrEmpty(updatedEntity.nvi_IncomeTaxNumber));
        } 
        #endregion

        #region IrbaRegisteredAuditorCode
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIrbaRegisteredAuditorCode_IrbaRegisteredAuditorCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IrbaRegisteredAuditorCode = "464465231"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IRBARegisteredAuditorCode == int.Parse(supplierAccount.IrbaRegisteredAuditorCode), $"Expected: {supplierAccount.IrbaRegisteredAuditorCode} Got: {updatedEntity.nvi_IRBARegisteredAuditorCode}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIrbaRegisteredAuditorCode_IrbaRegisteredAuditorCodeNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IRBARegisteredAuditorCode == null);
        } 
        #endregion

        #region IsAcceptdUnderStandAffidavid
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsAcceptedUnderStandAffidavidTrue_IsAcceptedUnderStandAffidavidTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsAcceptedUnderStandAffidavid = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsAcceptedUnderstandAffidavid == supplierAccount.IsAcceptedUnderStandAffidavid, $"Expected: {supplierAccount.IsAcceptedUnderStandAffidavid} Got: {updatedEntity.nvi_IsAcceptedUnderstandAffidavid}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsAcceptedUnderStandAffidavidFalse_IsAcceptedUnderStandAffidavidFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsAcceptedUnderStandAffidavid = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsAcceptedUnderstandAffidavid == supplierAccount.IsAcceptedUnderStandAffidavid, $"Expected: {supplierAccount.IsAcceptedUnderStandAffidavid} Got: {updatedEntity.nvi_IsAcceptedUnderstandAffidavid}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIsAcceptedUnderStandAffidavid_IsAcceptedUnderStandAffidavidNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IRBARegisteredAuditorCode == null);
        } 
        #endregion

        #region IsActive
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsActiveTrue_IsActiveTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsActive = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == supplierAccount.IsActive, $"Expected: {supplierAccount.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsActiveFalse_IsActiveFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsActive = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == supplierAccount.IsActive, $"Expected: {supplierAccount.IsActive} Got: {updatedEntity.nvi_IsActive}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIsActive_IsActiveNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsActive == null);
        }
            #endregion

        #region IsListedOnStockExchange
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsListedOnStockExchangeTrue_IsListedOnStockExchangeTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsListedOnStockExchange = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsListedOnStockExchange == supplierAccount.IsListedOnStockExchange, $"Expected: {supplierAccount.IsListedOnStockExchange} Got: {updatedEntity.nvi_IsListedOnStockExchange}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsListedOnStockExchangeFalse_IsListedOnStockExchangeFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsListedOnStockExchange = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsListedOnStockExchange == supplierAccount.IsListedOnStockExchange, $"Expected: {supplierAccount.IsListedOnStockExchange} Got: {updatedEntity.nvi_IsListedOnStockExchange}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIsListedOnStockExchange_IsListedOnStockExchangeNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsListedOnStockExchange == null);
        }
        #endregion

        #region IsOwnedByNaturalSAPerson
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsOwnedByNaturalSAPersonTrue_IsOwnedByNaturalSAPersonTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsOwnedByNaturalSAPerson = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsOwnedByNaturalSAPerson == supplierAccount.IsOwnedByNaturalSAPerson, $"Expected: {supplierAccount.IsOwnedByNaturalSAPerson} Got: {updatedEntity.nvi_IsOwnedByNaturalSAPerson}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsOwnedByNaturalSAPersonFalse_IsOwnedByNaturalSAPersonFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsOwnedByNaturalSAPerson = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsOwnedByNaturalSAPerson == supplierAccount.IsOwnedByNaturalSAPerson, $"Expected: {supplierAccount.IsOwnedByNaturalSAPerson} Got: {updatedEntity.nvi_IsOwnedByNaturalSAPerson}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIsOwnedByNaturalSAPerson_IsOwnedByNaturalSAPersonNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsOwnedByNaturalSAPerson == null);
        }

        #endregion

        #region IsPinProvided
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsPinProvidedTrue_IsPinProvidedTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsPinProvided = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsPINProvided == supplierAccount.IsPinProvided, $"Expected: {supplierAccount.IsPinProvided} Got: {updatedEntity.nvi_IsPINProvided}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsPinProvidedFalse_IsPinProvidedFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsPinProvided = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsPINProvided == supplierAccount.IsPinProvided, $"Expected: {supplierAccount.IsPinProvided} Got: {updatedEntity.nvi_IsPINProvided}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotIsPinProvided_IsPinProvidedNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsPINProvided == null);
        }

        #endregion

        #region IsRegistered
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsRegisteredTrue_IsRegisteredTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsRegistered = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsRegistered == supplierAccount.IsRegistered, $"Expected: {supplierAccount.IsRegistered} Got: {updatedEntity.nvi_IsRegistered}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsRegisteredFalse_IsRegisteredFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsRegistered = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsRegistered == supplierAccount.IsRegistered, $"Expected: {supplierAccount.IsRegistered} Got: {updatedEntity.nvi_IsRegistered}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotIsRegistered_IsRegisteredNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsRegistered == null);
        }

        #endregion

        #region IsValidCertificate
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsValidCertificateTrue_IsValidCertificateTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsValidCertificate = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsValidCertificate == supplierAccount.IsValidCertificate, $"Expected: {supplierAccount.IsValidCertificate} Got: {updatedEntity.nvi_IsValidCertificate}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsValidCertificateFalse_IsValidCertificateFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsValidCertificate = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsValidCertificate == supplierAccount.IsValidCertificate, $"Expected: {supplierAccount.IsValidCertificate} Got: {updatedEntity.nvi_IsValidCertificate}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIsValidCertificate_IsValidCertificateNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsValidCertificate == null);
        }

        #endregion

        #region IsVatVendor
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsVatVendorTrue_IsVatVendorTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsVatVendor = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsVatVendor == supplierAccount.IsVatVendor, $"Expected: {supplierAccount.IsVatVendor} Got: {updatedEntity.nvi_IsValidCertificate}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenIsVatVendorFalse_IsVatVendorFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                IsVatVendor = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsVatVendor == supplierAccount.IsVatVendor, $"Expected: {supplierAccount.IsVatVendor} Got: {updatedEntity.nvi_IsVatVendor}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenIsVatVendor_IsVatVendorNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_IsVatVendor == null);
        }

        #endregion

        #region LastDateModified

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                LastDateModified = DateTime.Now.ToLocalTime()
        };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified.Value.ToShortDateString() == supplierAccount.LastDateModified.Value.ToShortDateString(), $"Expected: {supplierAccount.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {

            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified != null);
        }

        #endregion

        #region LastVerification
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenLastVerification_LastVerificationMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                LastVerification = new DateTime(2019,3,21).ToString()
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_LastVerification == DateTime.Parse(supplierAccount.LastVerification), $"Expected: {supplierAccount.LastVerification} Got: {updatedEntity.nvi_LastVerification}");
        }
        #endregion

        #region Name
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenName_NameMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                Name = "supplier"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.Name == supplierAccount.Name, $"Expected: {supplierAccount.Name} Got: {updatedEntity.Name}");
        }
        #endregion

        #region NonProfitOrganisationNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenNonProfitOrganisationNumber_NonProfitOrganisationNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                NonProfitOrganisationNumber = "34232"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_nonprofitorganisationnumber == supplierAccount.NonProfitOrganisationNumber, $"Expected: {supplierAccount.NonProfitOrganisationNumber} Got: {updatedEntity.nvi_nonprofitorganisationnumber}");
        }
        #endregion

        #region OosIdNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenOosIdNumber_OosIdNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                OosIdNumber = "123423"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_OoSIDNumber == supplierAccount.OosIdNumber, $"Expected: {supplierAccount.OosIdNumber} Got: {updatedEntity.nvi_OoSIDNumber}");
        }
        #endregion

        #region PayeNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenPayeNumber_PayeNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                PayeNumber = "235324"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_PAYENumber == supplierAccount.PayeNumber, $"Expected: {supplierAccount.PayeNumber} Got: {updatedEntity.nvi_PAYENumber}");
        }
        #endregion

        #region SACompanyNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSACompanyNumber_SACompanyNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SACompanyNumber = "342432423"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_sacompanynumber == supplierAccount.SACompanyNumber, $"Expected: {supplierAccount.SACompanyNumber} Got: {updatedEntity.nvi_sacompanynumber}");
        }
        #endregion

        #region SanasAccreditedAgencyCode
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSanasAccreditedAgencyCode_SanasAccreditedAgencyCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SanasAccreditedAgencyCode = "34333"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SANASAccreditedAgencyCode == supplierAccount.SanasAccreditedAgencyCode, $"Expected: {supplierAccount.SanasAccreditedAgencyCode} Got: {updatedEntity.nvi_SANASAccreditedAgencyCode}");
        }
        #endregion

        #region SATrustReistratioNnumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSATrustReistratioNnumber_SATrustReistratioNnumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SATrustReistratioNnumber = "948357"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_satrustreistrationnumber == supplierAccount.SATrustReistratioNnumber, $"Expected: {supplierAccount.SATrustReistratioNnumber} Got: {updatedEntity.nvi_satrustreistrationnumber}");
        }
        #endregion

        #region SupplierFlagDescription
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierFlagDescription_SupplierFlagDescriptionMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierFlagDescription = "dsfdsf"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagDescription == supplierAccount.SupplierFlagDescription, $"Expected: {supplierAccount.SupplierFlagDescription} Got: {updatedEntity.nvi_SupplierFlagDescription}");
        }
        #endregion

        #region SupplierFlagDetails
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierFlagDetails_SupplierFlagDetailsMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierFlagDetails = "3433434343dfadfafsasdf"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagDetails == supplierAccount.SupplierFlagDetails, $"Expected: {supplierAccount.SupplierFlagDetails} Got: {updatedEntity.nvi_SupplierFlagDetails}");
        }
        #endregion

        #region SupplierFlagLastVerificationDate
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierFlagLastVerificationDate_SupplierFlagLastVerificationDateMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierFlagLastVerificationDate = new DateTime(2019,02,28).ToString()
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagLastVerificationdate == DateTime.Parse(supplierAccount.SupplierFlagLastVerificationDate), $"Expected: {supplierAccount.SupplierFlagLastVerificationDate} Got: {updatedEntity.nvi_SupplierFlagLastVerificationdate}");
        }
        #endregion
        
        #region SupplierFlagType
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierFlagType_SupplierFlagTypeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierFlagType = "5"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagType == supplierAccount.SupplierFlagType, $"Expected: {supplierAccount.SupplierFlagType} Got: {updatedEntity.nvi_SupplierFlagType}");
        }
        #endregion

        #region SupplierFlagvalueo
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierFlagvalueoTrue_SupplierFlagvalueoTrueMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierFlagvalueo = true
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_supplierflagvalueo == supplierAccount.SupplierFlagvalueo, $"Expected: {supplierAccount.SupplierFlagvalueo} Got: {updatedEntity.nvi_supplierflagvalueo}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierFlagvalueoFalse_SupplierFlagvalueoFalseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierFlagvalueo = false
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_supplierflagvalueo == supplierAccount.SupplierFlagvalueo, $"Expected: {supplierAccount.SupplierFlagvalueo} Got: {updatedEntity.nvi_supplierflagvalueo}");
        }

        [TestMethod]
        public void SetupSupplierIdentificationEntity_NotGivenSupplierFlagvalueo_SupplierFlagvalueoNotMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_SupplierFlagValue == null);
        }

        #endregion

        #region SupplierLegalName
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierLegalName_SupplierLegalNameMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierLegalName = "dffsafdaswf"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.Name == supplierAccount.SupplierLegalName, $"Expected: {supplierAccount.SupplierLegalName} Got: {updatedEntity.Name}");
        }
        #endregion

        #region SupplierReferenceNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierReferenceNumber_SupplierReferenceNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierReferenceNumber = "dfdafasfds"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_SupplierReferenceNumber == supplierAccount.SupplierReferenceNumber, $"Expected: {supplierAccount.SupplierReferenceNumber} Got: {updatedEntity.new_SupplierReferenceNumber}");
        }
        #endregion

        #region SupplierStateCode
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierStateCode_SupplierStateCodeMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierStateCode = "3"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_supplierstatecode == supplierAccount.SupplierStateCode, $"Expected: {supplierAccount.SupplierStateCode} Got: {updatedEntity.nvi_supplierstatecode}");
        }
        #endregion


        #region SupplierTradingName
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenSupplierTradingName_SupplierTradingNameMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                SupplierTradingName = "dfadfadfas"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.new_SupplierTradingName == supplierAccount.SupplierTradingName, $"Expected: {supplierAccount.SupplierTradingName} Got: {updatedEntity.new_SupplierTradingName}");
        }
        #endregion

        #region UniqueRegistrationReferencenNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenUniqueRegistrationReferencenNumber_UniqueRegistrationReferencenNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                UniqueRegistrationReferencenNumber = Guid.NewGuid().ToString()
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == supplierAccount.UniqueRegistrationReferencenNumber, $"Expected: {supplierAccount.UniqueRegistrationReferencenNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }
        #endregion

        #region ValidationResponse
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenValidationResponse_ValidationResponseMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                ValidationResponse = "asdfasdfa"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_ValidationResponse == supplierAccount.ValidationResponse, $"Expected: {supplierAccount.ValidationResponse} Got: {updatedEntity.nvi_ValidationResponse}");
        }
        #endregion

        #region WorkPermitNumber
        [TestMethod]
        public void SetupSupplierIdentificationEntity_GivenWorkPermitNumber_WorkPermitNumberMapped()
        {
            SupplierAccount supplierAccount = new SupplierAccount()
            {
                WorkPermitNumber = "35434243"
            };
            var entity = new Account();

            var repo = new AccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetupSupplierIdentificationEntity(supplierAccount, 0);

            Assert.IsTrue(updatedEntity.nvi_workpermitnumber == supplierAccount.WorkPermitNumber, $"Expected: {supplierAccount.WorkPermitNumber} Got: {updatedEntity.nvi_workpermitnumber}");
        }
        #endregion

    }
}
