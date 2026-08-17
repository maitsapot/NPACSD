--update s
--set s.CrmProcessed = 1
--  FROM [CSDRecon].[dbo].[CrmAccreditations] a
--  join CSDStgV2_Sync.dbo.SupplierAccreditation s
--  on a.nvi_csdsupplieraccreditationid = s.SupplierAccreditationID
--  --(169308 row(s) affected)

--update s
--set s.CrmProcessed = 1
--  FROM [CSDRecon].[dbo].[CrmAddresses] c
--  join CSDStgV2_Sync.dbo.SupplierAddress s
--  on c.nvi_supplieraddressId = s.SupplierAddressID
--  --(1449228 row(s) affected)

--update s
--set s.CrmProcessed = 1
--from CSDRecon.dbo.CrmBankAccounts c
--join CSDStgV2_Sync.dbo.SupplierBankAccount s
--on c.nvi_CsdBankAccountId = s.BankAccountID
-- --(795840 row(s) affected)

--update m
--set m.CrmProcessed = 1
--from CSDRecon.dbo.CrmCommodities c
--join CSDStgV2_Sync.dbo.MDCommodity m
--on c.nvi_commoditycode = m.Code
-- --(79886 row(s) affected)

--update m
--set m.CrmProcessed = 1
--from CSDRecon.dbo.CrmCommodityClasses c
--join CSDStgV2_Sync.dbo.MDCommodityClass m
--on c.nvi_code = m.Code
--(6298 row(s) affected)

--update s
--set s.CrmProcessed = 1
--from CSDRecon.dbo.CrmCommodityGroups c
--join CSDStgV2_Sync.dbo.SupplierCommodityGroup s
--on c.nvi_commoditygroupid = s.CommodityGroupID
--(2585354 row(s) affected)

--update s
--set s.CrmProcessed = 1
--from CSDRecon.dbo.CrmContacts c
--join CSDStgV2_Sync.dbo.SupplierContact s
--on c.nvi_suppliercontactid = s.SupplierContactID
--(904138 row(s) affected)

--update s
--set s.CrmProcessed = 1
--from CSDRecon.dbo.CrmDirectorFlags c
--join CSDStgV2_Sync.dbo.SupplierDirectorFlags s
--on c.nvi_CSDSupplierDirectorFlagID = s.DirectorSupplierFlagsID
--(4022612 row(s) affected)

--update si
--set si.CrmProcessed = 1
--from CSDRecon.dbo.CrmSuppliers s
--join CSDStgV2_Sync.dbo.SupplierIdentification si
--on s.new_csdsuppliernr = si.SupplierNumber
--and s.nvi_uniqueregistrationreferencenumber = si.UniqueRegistrationReferenceNumber
---- (836394 row(s) affected)
