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
    public class AddressTests
    {
        public AddressTests()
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
        public void SetupSupplierIdentificationEntity_GivenEmptySupplierAccount_NoErrorThrown()
        {
            SupplierAddress SupplierAddress = new SupplierAddress();
            var entity = new nvi_adresses();

            Mock<IOrganizationService> mockCrmService = new Mock<IOrganizationService>();
            var orgService = mockCrmService.Object;

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);


        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenAddressId_AddressIdMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                AddressId = "234423"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_supplieraddressId == SupplierAddress.AddressId, $"Expected: {SupplierAddress.AddressId} Got: {updatedEntity.nvi_supplieraddressId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenAddressLine1_AddressLine1Mapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                AddressLine1 = "234324"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_AddressLine1 == SupplierAddress.AddressLine1, $"Expected: {SupplierAddress.AddressLine1} Got: {updatedEntity.nvi_AddressLine1}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenAddressLine2_AddressLine2Mapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                AddressLine2 = "adfafdsfsd"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_AddressLine2 == SupplierAddress.AddressLine2, $"Expected: {SupplierAddress.AddressLine2} Got: {updatedEntity.nvi_AddressLine2}");
        }

        //[TestMethod]
        //public void SetSupplierAddressInfo_GivenAddressTypeCodeo_AddressTypeCodeoMapped()
        //{
        //    SupplierAddress SupplierAddress = new SupplierAddress()
        //    {
        //        AddressTypeCodeo = x
        //    };
        //    var entity = new nvi_adresses();

        //    var repo = new AddressRepository(orgService, new ImportConfiguration())
        //    {
        //        service = orgService
        //    };

        //    var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

        //    Assert.IsTrue(updatedEntity.nvi_lastdatemodified == SupplierAddress.AddressTypeCodeo, $"Expected: {SupplierAddress.AddressTypeCodeo} Got: {updatedEntity.nvi_lastdatemodified}");
        //}

        [TestMethod]
        public void SetSupplierAddressInfo_GivenCityCode_CityCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                CityCode = "45656"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_citycodeId.Id != null, $"Got: {updatedEntity.nvi_citycodeId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenCountryCode_CountryCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                CountryCode = "RSA"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_countrycodeId != null, $"Got: {updatedEntity.nvi_countrycodeId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenDistrictCode_DistrictCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                DistrictCode = "dsfsf"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_districtcodeId != null, $"Expected: {SupplierAddress.DistrictCode} Got: {updatedEntity.nvi_districtcodeId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenEditDate_EditDateMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                EditDate = new DateTime(2016,4,9)
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_editdate == SupplierAddress.EditDate, $"Expected: {SupplierAddress.EditDate} Got: {updatedEntity.nvi_editdate}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsActiveTrue_IsActiveMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsActive = true
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_isactive == SupplierAddress.IsActive, $"Expected: {SupplierAddress.IsActive} Got: {updatedEntity.nvi_isactive}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsActiveFalse_IsActiveMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsActive = false
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_isactive == SupplierAddress.IsActive, $"Expected: {SupplierAddress.IsActive} Got: {updatedEntity.nvi_isactive}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsDeliveryAddress_IsDeliveryAddressMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsDeliveryAddress = true
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_isdeliveryaddress == SupplierAddress.IsDeliveryAddress, $"Expected: {SupplierAddress.IsDeliveryAddress} Got: {updatedEntity.nvi_isdeliveryaddress}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsPaymentAddress_IsPaymentAddressMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsPaymentAddress = true
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_ispaymentaddress == SupplierAddress.IsPaymentAddress, $"Expected: {SupplierAddress.IsPaymentAddress} Got: {updatedEntity.nvi_ispaymentaddress}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsPhysicalAddress_IsPhysicalAddressMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsPhysicalAddress = true
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_isphysicaladdress == SupplierAddress.IsPhysicalAddress, $"Expected: {SupplierAddress.IsPhysicalAddress} Got: {updatedEntity.nvi_isphysicaladdress}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsPostalAddress_IsPostalAddressMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsPostalAddress = true
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_ispostaladdress == SupplierAddress.IsPostalAddress, $"Expected: {SupplierAddress.IsPostalAddress} Got: {updatedEntity.nvi_ispostaladdress}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenIsPreferred_IsPreferredMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                IsPreferred = true
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_IsPreferred == SupplierAddress.IsPreferred, $"Expected: {SupplierAddress.IsPreferred} Got: {updatedEntity.nvi_IsPreferred}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenLastDateModified_LastDateModifiedMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                LastDateModified = new DateTime(2019,7,5)
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_lastdatemodified == SupplierAddress.LastDateModified, $"Expected: {SupplierAddress.LastDateModified} Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenMunicipalityCode_MunicipalityCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                MunicipalityCode = "324324"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_municipalitycodeId != null, $"Got: {updatedEntity.nvi_municipalitycodeId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenProvinceCode_ProvinceCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                ProvinceCode = "4"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_provincecodeId != null, $"Got: {updatedEntity.nvi_lastdatemodified}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenSuburbCode_SuburbCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                SuburbCode = "465"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_suburbcodeId != null, $"Expected: {SupplierAddress.SuburbCode} Got: {updatedEntity.nvi_suburbcodeId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenSupplierAddressId_SupplierAddressIdMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                SupplierAddressId = 48654
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_supplieraddressId == SupplierAddress.SupplierAddressId.ToString(), $"Expected: {SupplierAddress.SupplierAddressId} Got: {updatedEntity.nvi_supplieraddressId}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenUniqueRegistrationReferenceNumber_UniqueRegistrationReferenceNumberMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                UniqueRegistrationReferenceNumber = Guid.NewGuid().ToString()
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_uniqueregistrationreferencenumber == SupplierAddress.UniqueRegistrationReferenceNumber, $"Expected: {SupplierAddress.UniqueRegistrationReferenceNumber} Got: {updatedEntity.nvi_uniqueregistrationreferencenumber}");
        }

        [TestMethod]
        public void SetSupplierAddressInfo_GivenWardCode_WardCodeMapped()
        {
            SupplierAddress SupplierAddress = new SupplierAddress()
            {
                WardCode = "4664"
            };
            var entity = new nvi_adresses();

            var repo = new AddressRepository(orgService, new ImportConfiguration())
            {
                service = orgService
            };

            var updatedEntity = repo.SetSupplierAddressInfo(SupplierAddress,0,0);

            Assert.IsTrue(updatedEntity.nvi_wardcodeId != null, $"Got: {updatedEntity.nvi_wardcodeId}");
        }

    }
}
