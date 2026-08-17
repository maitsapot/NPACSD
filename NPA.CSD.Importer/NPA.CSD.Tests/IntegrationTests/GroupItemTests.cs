using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using NPA.Bindings;
using NPA.CSD.Importer;
using NPA.CSD.Objects.Helper;
using NPA.CSD.Repositories;
using NPA.XRM.Connector;
using System;

namespace NPA.CSD.Tests.IntegrationTests
{
    [TestClass]
    public class GroupItemTests
    {
        IOrganizationService _service;

        [TestInitialize]
        public void Start()
        {
            var crmConnection = new CrmConnection();
            _service = crmConnection.GetConnection();
        }



        [TestMethod]
        [Ignore]
        //ran to completion => 103 items inserted
        public void dataimport_MAAA0966644()
        {
            //D8B6DAB3-BA20-EB11-B6F9-00155D03DB14	MAAA0966644
            SupplierCommodityRepository repo = new SupplierCommodityRepository(_service, new ImportConfiguration());
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("D8B6DAB3-BA20-EB11-B6F9-00155D03DB14"),
                ItemCount = 0,
                SupplierNumber = "MAAA0966644"
            });

        }

        [TestMethod]
        public void dataimport_15_06()
        {
            //MAAA1092152, MAAA1092150)
            //580C1A68-5DCD-EB11-AA38-00155D05812B	MAAA1092150
            //7E0C1A68-5DCD-EB11-AA38-00155D05812B	MAAA1092152
            SupplierCommodityRepository repo = new SupplierCommodityRepository(_service, new ImportConfiguration());
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("580C1A68-5DCD-EB11-AA38-00155D05812B"),
                ItemCount = 0,
                SupplierNumber = "MAAA1092150"
            });
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("7E0C1A68-5DCD-EB11-AA38-00155D05812B"),
                ItemCount = 0,
                SupplierNumber = "MAAA1092152"
            });
        }

        [TestMethod]
        public void dataimport_17_06()
        {
            //MAAA1093706, MAAA1093532.  
            SupplierCommodityRepository repo = new SupplierCommodityRepository(_service, new ImportConfiguration());
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("41138F93-37CF-EB11-AA38-00155D05812B"),
                ItemCount = 0,
                SupplierNumber = "MAAA1093532"
            });
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("43757EA5-37CF-EB11-AA38-00155D05812B"),
                ItemCount = 0,
                SupplierNumber = "MAAA1093706"
            });
        }

        [TestMethod]
        public void dataimport_23_06()
        {
            //MAAA1096769, MAAA1096517 
            //0F7DE006-07D5-EB11-9A6B-00155D7F0674	MAAA1096517
            //2991BB2A-07D5-EB11-9A6B-00155D7F0674	MAAA1096769
            //
            SupplierCommodityRepository repo = new SupplierCommodityRepository(_service, new ImportConfiguration());
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("0F7DE006-07D5-EB11-9A6B-00155D7F0674"),
                ItemCount = 0,
                SupplierNumber = "MAAA1096517"
            });
            repo.ImportGroupBySupplier(new SupplierWithCount
            {
                AccountId = new Guid("2991BB2A-07D5-EB11-9A6B-00155D7F0674"),
                ItemCount = 0,
                SupplierNumber = "MAAA1096769"
            });
        }

        [TestMethod]
        public void dataimport_27_06()
        {
            //MAAA1096769, MAAA1096517 
            
        }
    }
}
