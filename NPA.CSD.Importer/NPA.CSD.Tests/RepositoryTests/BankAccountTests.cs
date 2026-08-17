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
    public class BankAccountTests
    {
        public BankAccountTests()
        {
            //
            // TODO: Add constructor logic here
            //
            orgService = MockCrmService.Create();
            publicOptionSetTrue = new OptionSetValue(917450000);
            publicOptionSetFalse = new OptionSetValue(917450001);
        }

        IOrganizationService orgService;
        OptionSetValue publicOptionSetTrue;
        OptionSetValue publicOptionSetFalse;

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
        public void SetupSupplierIdentificationEntity_GivenEmptySupplierAccount_NoErrorThrown()
        {
            SupplierBankAccount bankAccount = new SupplierBankAccount();
            var entity = new nvi_bankaccount();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(bankAccount,0,0);


        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenAccountHolder_AccountHolderMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                AccountHolder = "asdfasfd"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_AccountHolder == cSDSupplierBankAccount.AccountHolder, $"Expected: {cSDSupplierBankAccount.AccountHolder} Got: {updatedEntity.nvi_AccountHolder}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenAccountNumber_AccountNumberMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                AccountNumber = "3242434"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_AccountNumber == cSDSupplierBankAccount.AccountNumber, $"Expected: {cSDSupplierBankAccount.AccountNumber} Got: {updatedEntity.nvi_AccountNumber}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenAddressLine1_AddressLine1Mapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                AddressLine1 = "afdads"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_AddressLine1 == cSDSupplierBankAccount.AddressLine1, $"Expected: {cSDSupplierBankAccount.AddressLine1} Got: {updatedEntity.nvi_AddressLine1}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenAddressLine2_AddressLine2Mapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                AddressLine2 = "adfas"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_AddressLine2 == cSDSupplierBankAccount.AddressLine2, $"Expected: {cSDSupplierBankAccount.AddressLine2} Got: {updatedEntity.nvi_AddressLine2}");
        }


        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBankAccountId_BankAccountIdMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BankAccountId = "123421"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_CsdBankAccountId == cSDSupplierBankAccount.BankAccountId, $"Expected: {cSDSupplierBankAccount.BankAccountId} Got: {updatedEntity.nvi_CsdBankAccountId}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBankAccountStatusCode_BankAccountStatusCodeMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BankAccountStatusCode = "03"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BankAccountStatusCode == cSDSupplierBankAccount.BankAccountStatusCode.ToString(), $"Expected: {cSDSupplierBankAccount.BankAccountStatusCode} Got: {updatedEntity.nvi_BankAccountStatusCode}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBankAccountTypeCode_BankAccountTypeCodeMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BankAccountTypeCode = 44
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BankAccountTypeCode == cSDSupplierBankAccount.BankAccountTypeCode.ToString(), $"Expected: {cSDSupplierBankAccount.BankAccountTypeCode} Got: {updatedEntity.nvi_BankAccountTypeCode}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBankAccountVerificationDate_BankAccountVerificationDateMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BankAccountVerificationDate = new DateTime(2017,3,11).ToString()
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BankAccountVerficationDate == DateTime.Parse(cSDSupplierBankAccount.BankAccountVerificationDate), $"Expected: {cSDSupplierBankAccount.BankAccountVerificationDate} Got: {updatedEntity.nvi_BankAccountVerficationDate}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBankCode_BankCodeMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BankCode = "asdffas"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BankCode == cSDSupplierBankAccount.BankCode, $"Expected: {cSDSupplierBankAccount.BankCode} Got: {updatedEntity.nvi_BankCode}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBankName_BankNameMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BankName = "asdfsad"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BankName == cSDSupplierBankAccount.BankName, $"Expected: {cSDSupplierBankAccount.BankName} Got: {updatedEntity.nvi_BankName}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBranchName_BranchNameMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BranchName = "hsrg"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BranchName == cSDSupplierBankAccount.BranchName, $"Expected: {cSDSupplierBankAccount.BranchName} Got: {updatedEntity.nvi_BranchName}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenBranchNumber_BranchNumberMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                BranchNumber = "342423"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_BranchNumber == cSDSupplierBankAccount.BranchNumber, $"Expected: {cSDSupplierBankAccount.BranchNumber} Got: {updatedEntity.nvi_BranchNumber}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenCountryCode_CountryCodeMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                CountryCode = "adsfa"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_CountryCode == cSDSupplierBankAccount.CountryCode, $"Expected: {cSDSupplierBankAccount.CountryCode} Got: {updatedEntity.nvi_CountryCode}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenCreatedDate_CreatedDateMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                CreatedDate = new DateTime(2015,3,2)
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_CreatedDate == cSDSupplierBankAccount.CreatedDate, $"Expected: {cSDSupplierBankAccount.CreatedDate} Got: {updatedEntity.nvi_CreatedDate}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenEditDate_EditDateMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                EditDate = new DateTime(2016, 3, 2)
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_EditDate == cSDSupplierBankAccount.EditDate, $"Expected: {cSDSupplierBankAccount.EditDate} Got: {updatedEntity.nvi_EditDate}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenFirstName_FirstNameMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                FirstName = "TGRF"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_FirstName == cSDSupplierBankAccount.FirstName, $"Expected: {cSDSupplierBankAccount.FirstName} Got: {updatedEntity.nvi_FirstName}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenIsActive_IsActiveMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                IsActive = true
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_isactive == cSDSupplierBankAccount.IsActive, $"Expected: {cSDSupplierBankAccount.IsActive} Got: {updatedEntity.nvi_isactive}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenIsForeignBankAccount_IsForeignBankAccountMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                IsForeignBankAccount = true
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_isforeignbankaccount == cSDSupplierBankAccount.IsForeignBankAccount, $"Expected: {cSDSupplierBankAccount.IsForeignBankAccount} Got: {updatedEntity.nvi_isforeignbankaccount}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenIsIdentifierLinkedAtBank_IsIdentifierLinkedAtBankMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                IsIdentifierLinkedAtBank = true.ToString()
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsIdentifierLinkedAtBank.Value == publicOptionSetTrue.Value, $"Expected: {cSDSupplierBankAccount.IsIdentifierLinkedAtBank} Got: {updatedEntity.nvi_IsIdentifierLinkedAtBank}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenIsPreferredAccount_IsPreferredAccountMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                IsPreferredAccount = true
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_ispreferredaccount == cSDSupplierBankAccount.IsPreferredAccount, $"Expected: {cSDSupplierBankAccount.IsPreferredAccount} Got: {updatedEntity.nvi_ispreferredaccount}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenIsShareFundingAccount_IsShareFundingAccountMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                IsShareFundingAccount = true.ToString()
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsShareFundingAccount.Value == publicOptionSetTrue.Value, $"Expected: {cSDSupplierBankAccount.IsShareFundingAccount} Got: {updatedEntity.nvi_IsShareFundingAccount}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                LastDateModified = new DateTime(2019,2,3)
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified == cSDSupplierBankAccount.LastDateModified, $"Expected: {cSDSupplierBankAccount.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenLastName_LastNameMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                LastName = "vxbxv"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_LastName == cSDSupplierBankAccount.LastName, $"Expected: {cSDSupplierBankAccount.LastName} Got: {updatedEntity.nvi_LastName}");
        }

        //[TestMethod]
        //public void SetSupplierBankAccountInfo_GivenName_NameMapped()
        //{
        //    SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
        //    {
        //        Name = x
        //    };
        //    var entity = new nvi_bankaccount();

        //    var repo = new BankAccountRepository(orgService, new ImportConfiguration())
        //    {
        //        service = orgService
        //    };

        //    var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

        //    Assert.IsTrue(updatedEntity.nvi_lastdatemodified == cSDSupplierBankAccount.Name, $"Expected: {cSDSupplierBankAccount.Name} Got: {updatedEntity.nvi_lastdatemodified}");
        //}

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenSupplierBankAccountId_SupplierBankAccountIdMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                SupplierBankAccountId = 34223443
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_SupplierBankAccountId == cSDSupplierBankAccount.SupplierBankAccountId.ToString(), $"Expected: {cSDSupplierBankAccount.SupplierBankAccountId} Got: {updatedEntity.nvi_SupplierBankAccountId}");
        }

        //[TestMethod]
        //public void SetSupplierBankAccountInfo_GivenSupplierID_SupplierIDMapped()
        //{
        //    SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
        //    {
        //        SupplierID = x
        //    };
        //    var entity = new nvi_bankaccount();

        //    var repo = new BankAccountRepository(orgService, new ImportConfiguration())
        //    {
        //        service = orgService
        //    };

        //    var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

        //    Assert.IsTrue(updatedEntity.nvi_lastdatemodified == cSDSupplierBankAccount.SupplierID, $"Expected: {cSDSupplierBankAccount.SupplierID} Got: {updatedEntity.nvi_lastdatemodified}");
        //}

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenTitle_TitleMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                Title = "fagfd"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_Title == cSDSupplierBankAccount.Title, $"Expected: {cSDSupplierBankAccount.Title} Got: {updatedEntity.nvi_Title}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == cSDSupplierBankAccount.UniqueRegistrationReferenceNumber, $"Expected: {cSDSupplierBankAccount.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }

        [TestMethod]
        public void SetSupplierBankAccountInfo_GivenZipCode_ZipCodeMapped()
        {
            SupplierBankAccount cSDSupplierBankAccount = new SupplierBankAccount()
            {
                ZipCode = "4684"
            };
            var entity = new nvi_bankaccount();

            var repo = new BankAccountRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierBankAccountInfo(cSDSupplierBankAccount,0,0);

            Assert.IsTrue(updatedEntity.nvi_ZipCode == cSDSupplierBankAccount.ZipCode, $"Expected: {cSDSupplierBankAccount.ZipCode} Got: {updatedEntity.nvi_ZipCode}");
        }

    }
}
