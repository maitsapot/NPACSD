using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class AccountRepository : BaseRepository, IAccountRepository
    {

        Dictionary<string, EntityReference> governmentTypeCodes = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> countries = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> idtypecodes = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> businestypecodes = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> supplierTypes = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> supplierSubTypes = new Dictionary<string, EntityReference>();
        OptionMetadata[] bbeeStatusOptions;

        List<KeyValuePair<string,Guid>> existingSupplierNumbers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;

        public AccountRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            Trace.WriteLine("Initializing Account Repository");
            Trace.WriteLine($"{DateTime.Now}");

            service = organizationService;
            stats = new RepoStatistics(ImportType.supplier.ToString());

            this.importType = ImportType.supplier.ToString();

            try
            {
                SetDateConfig();

                governmentTypeCodes = GetGovernmentTypeCodes();
                countries = GetCountries();
                idtypecodes = GetIdTypeCodes();
                businestypecodes = GetBusinessTypeCodes();
                supplierTypes = GetSupplierTypes();
                supplierSubTypes = GetSupplierSubTypes();

                bbeeStatusOptions = GetOptionSetValues(service, "account", "new_bbbeestatuslevel");

                existingSupplierNumbers = GetExistingSupplierWithSupplierNumbers();
                groupedSuppliers = existingSupplierNumbers.ToLookup(e => e.Key, e => e.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(stats.RecordType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }

            
        }

        private void SetDateConfig()
        {
            var dateConfig = GetImportDateConfiguration(service);
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_accountdefault") == true ? DateTime.Now.AddHours(-48) : (dateConfig.GetAttributeValue<DateTime?>("nvi_accountstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_accountdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_accountenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private Dictionary<string, EntityReference> GetSupplierTypes()
        {
            
            var businessStatusCodeQuery = new QueryExpression
            {
                EntityName = "nvi_suppliertype",
                ColumnSet = new ColumnSet("nvi_code", "nvi_suppliertypeid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var businessStatusCodes = service.RetrieveMultiple(businessStatusCodeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            stats.AddCacheStat("nvi_suppliertype",businessStatusCodes.Count);

            Trace.WriteLine("Supplier Type Lookups cached");

            return businessStatusCodes;
        }

        private Dictionary<string, EntityReference> GetSupplierSubTypes()
        {
            var businessStatusCodeQuery = new QueryExpression
            {
                EntityName = "nvi_suppliersubtype",
                ColumnSet = new ColumnSet("nvi_code", "nvi_suppliersubtypeid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var businessStatusCodes = service.RetrieveMultiple(businessStatusCodeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            stats.AddCacheStat("nvi_suppliersubtype",businessStatusCodes.Count);

            Trace.WriteLine("Supplier Sub Type Lookups cached");

            return businessStatusCodes;
        }

        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithSupplierNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            stats.AddCacheStat("suppliers",suppliersFromDb.Count());

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.new_csdsuppliernr, e.accountid)).ToList();
        }

        private Dictionary<string, EntityReference> GetBusinessTypeCodes()
        {
            var businessStatusCodeQuery = new QueryExpression
            {
                EntityName = "nvi_businessstatuscode",
                ColumnSet = new ColumnSet("nvi_code", "nvi_businessstatuscodeid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var businessStatusCodes = service.RetrieveMultiple(businessStatusCodeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            stats.AddCacheStat("nvi_businessstatuscode",businessStatusCodes.Count);

            Trace.WriteLine("Business State Code Lookups cached");

            return businessStatusCodes;
        }

        private Dictionary<string, EntityReference> GetIdTypeCodes()
        {
            

            var idTypeQuery = new QueryExpression
            {
                EntityName = "nvi_idtypeid",
                ColumnSet = new ColumnSet("nvi_code", "nvi_idtypeidid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var idTypes = service.RetrieveMultiple(idTypeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            stats.AddCacheStat("nvi_idtypeid",idTypes.Count);

            Trace.WriteLine("Id Type Lookups cached");

            return idtypecodes;

        }

        private Dictionary<string, EntityReference> GetCountries()
        {
            var countryOfOriginTypeQuery = new QueryExpression
            {
                EntityName = "nvi_countryoforigin",
                ColumnSet = new ColumnSet("nvi_code", "nvi_countryoforiginid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var countriesOfOrigin = service.RetrieveMultiple(countryOfOriginTypeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            stats.AddCacheStat("nvi_countryoforigin",countriesOfOrigin.Count);
            
            Trace.WriteLine("Country of Origin Lookups cached");
            
            return countriesOfOrigin;
        }

        private Dictionary<string, EntityReference> GetGovernmentTypeCodes()
        {
            var governmentTypeQuery = new QueryExpression
            {
                EntityName = "nvi_governmenttypecode",
                ColumnSet = new ColumnSet("nvi_code", "nvi_governmenttypecodeid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull)
                    }
                },
                Distinct = true
            };

            var governmentTypes = service.RetrieveMultiple(governmentTypeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            stats.AddCacheStat("nvi_governmenttypecode",governmentTypeCodes.Count);

            Trace.WriteLine("Government Type Lookups cached");

            return governmentTypes;
        }

        public async Task ImportAccounts()
        {
            try
            {
                Trace.WriteLine("Fetching Suppliers from CSD Database");
                var csdSuppliers = csdDatabase.uspGetSupplierAccountInformation().ToList();

                stats.totalRecords = csdSuppliers.Count;
                Trace.WriteLine($"{stats.totalRecords} Suppliers retrieved");


                Trace.WriteLine($"Mapping to local SupplierAccount objects");
                List<SupplierAccount> supplierAccounts = MapStoredProcResultToSupplierAccounts(csdSuppliers);

                Trace.WriteLine("Mapping to CRM Entities");
                List<Account> crmAccounts = supplierAccounts.Select((sa, index) => SetupSupplierIdentificationEntity(sa, index)).ToList();

                //clean out failed suppliers
                crmAccounts = crmAccounts.Where(a => a != null).ToList();

                stats.mappingSuccessCount = crmAccounts.Count;

                Trace.WriteLine($"{stats.mappingSuccessCount} mapped successfully");

                crmAccounts = FilterByDates(crmAccounts);

                stats.excludedByDate = stats.mappingSuccessCount - crmAccounts.Count;

                Trace.WriteLine($"{stats.excludedByDate} excluded by dates");

                crmAccounts.ForEach(supplier =>
                {
                    var existingSuppliers = CheckIfSupplierIdentificationExists(supplier.new_CSDSupplierNr);

                    if (existingSuppliers.Count > 0)
                    {
                        UpdateExisting(existingSuppliers, supplier);
                    }
                    else
                    {
                        CreateNew(supplier);
                    }
                });

                stats.totalInserts = createRequests.Count;
                stats.totalUpdates = updateRequests.Count;

                Trace.WriteLine($"{stats.totalUpdates} updates");
                Trace.WriteLine($"{stats.totalInserts} creations");
                
                Trace.WriteLine($"Running insert batches");
                var insertRunner = new InsertBatchRunner(service,_config,stats);
                await insertRunner.QueueBatches(createRequests);
                await insertRunner.ProcessBatches();
                
                Trace.WriteLine($"Running update batches");
                var updateRunner = new UpdateBatchRunner(service,_config,stats);
                await updateRunner.QueueBatches(updateRequests);
                await updateRunner.ProcessBatches();
                
            }
            catch (Exception ex)
            {
                FailureNotification(stats.RecordType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }

            stats.End();
        }

        private List<Account> FilterByDates(List<Account> crmAccounts)
        {
            crmAccounts = crmAccounts
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_csdeditdate") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_csdeditdate") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmAccounts.Count} using dates");

            return crmAccounts;
        }

        private List<SupplierAccount> MapStoredProcResultToSupplierAccounts(List<uspGetSupplierAccountInformation_Result> csdSuppliers)
        {
            var supplierAccounts = new List<SupplierAccount>();

            foreach (var SupplierAccountInfo in csdSuppliers)
            {
                try
                {
                    SupplierAccount supplierAccount = new SupplierAccount();
                    supplierAccount.UniqueRegistrationReferencenNumber = SupplierAccountInfo.CSD_SupplierIdentificationUniqueRegistrationReferenceNumber;
                    supplierAccount.SACompanyNumber = SupplierAccountInfo.CSD_SupplierIdentificationSACompanyNumber;
                    supplierAccount.SATrustReistratioNnumber = SupplierAccountInfo.CSD_SupplierIdentificationSATrustRegistrationNumber;
                    supplierAccount.NonProfitOrganisationNumber = SupplierAccountInfo.CSD_SupplierIdentificationNonProfitOrganisationNumber;
                    supplierAccount.Name = SupplierAccountInfo.CSD_SupplierIdentificationLegalName;
                    supplierAccount.ContactId = SupplierAccountInfo.CSD_SupplierContactContactID;
                    supplierAccount.CSDSupplierNr = SupplierAccountInfo.CSD_SupplierIdentificationCSDSupplierNumber;
                    supplierAccount.SupplierLegalName = SupplierAccountInfo.CSD_SupplierIdentificationLegalName;
                    supplierAccount.SupplierTradingName = SupplierAccountInfo.CSD_SupplierIdentificationTradingName;
                    supplierAccount.SupplierReferenceNumber = SupplierAccountInfo.CSD_SupplierIdentificationCSDSupplierNumber;
                    supplierAccount.CSDSupplierNr = SupplierAccountInfo.CSD_SupplierIdentificationCSDSupplierNumber;
                    supplierAccount.IdNumberNew = SupplierAccountInfo.CSD_SupplierContactSAIDNumber;
                    supplierAccount.SupplierFlagType = SupplierAccountInfo.CSD_SupplierFlagsSupplierFlagType;
                    supplierAccount.SupplierFlagDescription = SupplierAccountInfo.CSD_SupplierFlagsSupplierFlagDescription;
                    supplierAccount.SupplierFlagDetails = SupplierAccountInfo.CSD_SupplierFlagsSupplierFlagDescription;
                    supplierAccount.SupplierFlagvalueo = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierFlagsSupplierFlagValue) ? (SupplierAccountInfo.CSD_SupplierFlagsSupplierFlagValue.Equals("true") || SupplierAccountInfo.CSD_SupplierFlagsSupplierFlagValue.Equals("1")) : false;
                    supplierAccount.SupplierFlagLastVerificationDate = SupplierAccountInfo.CSD_SupplierIdentificationBusinessStatusLastVerificationDate;
                    supplierAccount.IsActive = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierIdentificationIsActive) ? (SupplierAccountInfo.CSD_SupplierIdentificationIsActive.Equals("1") || SupplierAccountInfo.CSD_SupplierIdentificationIsActive.Equals("true")) : false;
                    supplierAccount.ForeignIdNumber = SupplierAccountInfo.CSD_SupplierIdentificationForeignNumber;
                    supplierAccount.ForeignPassportNumber = SupplierAccountInfo.CSD_SupplierContactForeignPassportNumber;
                    supplierAccount.WorkPermitNumber = SupplierAccountInfo.CSD_SupplierIdentificationWorkPermitNumber;
                    supplierAccount.ForeignCompanyRegistrationNumber = SupplierAccountInfo.CSD_SupplierIdentificationForeignCompanyRegistrationNumber;
                    supplierAccount.ForeignTrustRegistrationNumber = SupplierAccountInfo.CSD_SupplierIdentificationForeignTrustRegistrationNumber;
                    supplierAccount.OosIdNumber = SupplierAccountInfo.CSD_SupplierIdentificationOoSIDNumber;
                    supplierAccount.IsListedOnStockExchange = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierIdentificationIsListedOnStockExchange) ? (SupplierAccountInfo.CSD_SupplierIdentificationIsListedOnStockExchange.Equals("1") || SupplierAccountInfo.CSD_SupplierIdentificationIsListedOnStockExchange.Equals("true")) : false;
                    supplierAccount.IsOwnedByNaturalSAPerson = string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierIdentificationIsOwnedByNaturalSAPerson) ? (SupplierAccountInfo.CSD_SupplierIdentificationIsOwnedByNaturalSAPerson.Equals("1") || SupplierAccountInfo.CSD_SupplierIdentificationIsOwnedByNaturalSAPerson.Equals("true")) : false;
                    supplierAccount.BbbeeCertificateNumber = SupplierAccountInfo.CSD_SupplierBBBEECertificateNumber;
                    supplierAccount.BbbeeCertificateType = SupplierAccountInfo.CSD_SupplierBBBEECertificateTypeCode;
                    supplierAccount.BbbeeStatusLevel = SupplierAccountInfo.CSD_SupplierBBBEEStatusLevelOfContributorCode;
                    supplierAccount.BbbeeIssueDate = string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierBBBEECertificateIssueDate) ? (DateTime?)null : DateTime.Parse(SupplierAccountInfo.CSD_SupplierBBBEECertificateIssueDate);
                    supplierAccount.BlackOwnership = string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierBBBEEBlackOwnership) ? null : (decimal?)Convert.ToDecimal(SupplierAccountInfo.CSD_SupplierBBBEEBlackOwnership, CultureInfo.InvariantCulture);
                    supplierAccount.BbbeeExpireyDate = string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierBBBEECertificateExpiryDate) ? (DateTime?)null : DateTime.Parse(SupplierAccountInfo.CSD_SupplierBBBEECertificateExpiryDate);
                    supplierAccount.BlackWomanOwnership = string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierBBBEEBlackWomanOwnership) ? null : (decimal?)Convert.ToDecimal(SupplierAccountInfo.CSD_SupplierBBBEEBlackWomanOwnership, CultureInfo.InvariantCulture);
                    supplierAccount.CertificateSignedBy = SupplierAccountInfo.CSD_SupplierBBBEECertificateSignedBy;
                    supplierAccount.CertificateSignDate = SupplierAccountInfo.CSD_SupplierBBBEECertificateSignDate;
                    supplierAccount.IsAcceptedUnderStandAffidavid = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierBBBEEIsAcceptUnderstandAffidavid) ? (SupplierAccountInfo.CSD_SupplierBBBEEIsAcceptUnderstandAffidavid.Equals("1") || SupplierAccountInfo.CSD_SupplierBBBEEIsAcceptUnderstandAffidavid.Equals("true")) : false;
                    supplierAccount.SanasAccreditedAgencyCode = SupplierAccountInfo.CSD_SupplierBBBEESANASAccreditedAgencyCode;
                    supplierAccount.IrbaRegisteredAuditorCode = SupplierAccountInfo.CSD_SupplierBBBEEIRBARegisteredAuditorCode;
                    supplierAccount.IsRegistered = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierTaxIsRegistered) ? (SupplierAccountInfo.CSD_SupplierTaxIsRegistered.Equals("1") || SupplierAccountInfo.CSD_SupplierTaxIsRegistered.Equals("true")) : false;
                    supplierAccount.IsVatVendor = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierTaxIsVATVendor) ? (SupplierAccountInfo.CSD_SupplierTaxIsVATVendor.Equals("1") || SupplierAccountInfo.CSD_SupplierTaxIsVATVendor.Equals("true")) : false;
                    supplierAccount.IncomeTaxNumber = SupplierAccountInfo.CSD_SupplierTaxIncomeTaxNumber;
                    supplierAccount.PayeNumber = SupplierAccountInfo.CSD_SupplierTaxPAYENumber;
                    supplierAccount.IsPinProvided = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierTaxIsVATVendor) ? (SupplierAccountInfo.CSD_SupplierTaxIsVATVendor.Equals("1") || SupplierAccountInfo.CSD_SupplierTaxIsVATVendor.Equals("true")) : false;
                    supplierAccount.IsValidCertificate = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierTaxIsValidCertificate) ? (SupplierAccountInfo.CSD_SupplierTaxIsValidCertificate.Equals("1") || SupplierAccountInfo.CSD_SupplierTaxIsValidCertificate.Equals("true")) : false;
                    supplierAccount.LastVerification = SupplierAccountInfo.CSD_SupplierBBBEELastVerificationDate;
                    supplierAccount.ValidationResponse = SupplierAccountInfo.CSD_SupplierTaxValidationResponse;
                    supplierAccount.LastDateModified = SupplierAccountInfo.CSD_SupplierIdentificationLastDateModified;

                    bool editDateValid = false;
                    DateTime editDate = new DateTime();

                    editDateValid = DateTime.TryParse(SupplierAccountInfo.CSD_SupplierIdentificationEditDate, out editDate);

                    if (editDateValid)
                    {
                        supplierAccount.EditDate = editDate;
                    }

                    supplierAccount.ContainsStateEmployedDirector = SupplierAccountInfo.CSD_ContainsStateEmployedDirector;

                    supplierAccount.GovernmentTypeCodeId = SupplierAccountInfo.CSD_SupplierIdentificationGovernmentTypeCode;
                    supplierAccount.CountryOfOriginCodeId = SupplierAccountInfo.CSD_SupplierIdentificationCountryOfOriginCode;
                    supplierAccount.IdTypeCodeId = SupplierAccountInfo.CSD_SupplierIdentificationIDTypeCode;
                    supplierAccount.BusinessStatusCodeId = SupplierAccountInfo.CSD_SupplierIdentificationBusinessStatusCode.ToString();
                    supplierAccount.SupplierTypeCode = SupplierAccountInfo.CSD_SupplierIdentificationSupplierTypeCode;
                    supplierAccount.SupplierSubTypeCode = SupplierAccountInfo.CSD_SupplierIdentificationSupplierSubTypeCode;
                    supplierAccount.VATNumber = SupplierAccountInfo.CSD_SupplierTaxVATNumber;

                    supplierAccount.ContactFullName = $"{SupplierAccountInfo.CSD_SupplierContactName} {SupplierAccountInfo.CSD_SupplierContactSurname}";
                    supplierAccount.ContactEmail = SupplierAccountInfo.CSD_SupplierContactEmailAddress;
                    supplierAccount.ContactCellPhone = SupplierAccountInfo.CSD_SupplierContactCellphoneNumber;

                    supplierAccount.TaxVerificationDate = !string.IsNullOrEmpty(SupplierAccountInfo.CSD_SupplierTaxLastVerificationDate) && !string.IsNullOrWhiteSpace(SupplierAccountInfo.CSD_SupplierTaxLastVerificationDate) ? DateTime.Parse(SupplierAccountInfo.CSD_SupplierTaxLastVerificationDate) : (DateTime?)null;


                    supplierAccounts.Add(supplierAccount);
                }
                catch (Exception ex)
                {
                    stats.mappingFailures.Add(new ErrorResult
                    {
                        RecordType = ImportType.supplier.ToString(),
                        OperationType = OperationType.Mapping,
                        Exception = ex,
                        Identifier = SupplierAccountInfo.CSD_SupplierIdentificationCSDSupplierNumber
                    });
                }
            }

            return supplierAccounts;
        }

        public Bindings.Account SetupSupplierIdentificationEntity(SupplierAccount CSDAccountInfo, int index)
        {
            try
            {
                if (index % 10000 == 0)
                {
                    Trace.WriteLine($"{index}/{stats.totalRecords} mapped. {stats.mappingFailures.Count} failed"); 
                }
                Bindings.Account supplieridentification = new Account();
                supplieridentification.nvi_contactid = !string.IsNullOrEmpty(CSDAccountInfo.ContactId) ? CSDAccountInfo.ContactId : string.Empty;

                //BEEE Information
                supplieridentification.new_BBBEECertificateNumber = CSDAccountInfo.BbbeeCertificateNumber;
                supplieridentification.new_BBBEEExpireyDate = CSDAccountInfo.BbbeeExpireyDate;
                supplieridentification.new_CSDSupplierNr = CSDAccountInfo.CSDSupplierNr;
                supplieridentification.new_BBBEEIssueDate = CSDAccountInfo.BbbeeIssueDate;
                supplieridentification.nvi_CertificateTypeCode = !string.IsNullOrEmpty(CSDAccountInfo.BbbeeCertificateType) ? int.Parse(CSDAccountInfo.BbbeeCertificateType) : (int?)null;
                supplieridentification.new_IDNumberNew = CSDAccountInfo.IdNumberNew != null ? CSDAccountInfo.IdNumberNew.ToString() : string.Empty;
                supplieridentification.new_Name = CSDAccountInfo.Name;
                supplieridentification.new_PassportNumber = !string.IsNullOrEmpty(CSDAccountInfo.ForeignPassportNumber) ? CSDAccountInfo.ForeignPassportNumber : string.Empty;
                supplieridentification.Name = CSDAccountInfo.SupplierLegalName;
                supplieridentification.new_SupplierTradingName = CSDAccountInfo.SupplierTradingName;
                supplieridentification.new_SupplierReferenceNumber = CSDAccountInfo.SupplierReferenceNumber;
                supplieridentification.nvi_bbbeecertificatetype = GetBbbeeCertificateType(CSDAccountInfo.BbbeeCertificateType);
                supplieridentification.new_BBBEEStatusLevel = GetBbbeeStatusLevel(CSDAccountInfo.BbbeeStatusLevel);
                supplieridentification.nvi_BlackOwnership = CSDAccountInfo.BlackOwnership != null ? CSDAccountInfo.BlackOwnership : null;
                supplieridentification.nvi_BlackWomanOwnership = CSDAccountInfo.BlackWomanOwnership != null ? CSDAccountInfo.BlackWomanOwnership : null;

                if (!string.IsNullOrEmpty(CSDAccountInfo.BusinessStatusCodeId) && businestypecodes.ContainsKey(CSDAccountInfo.BusinessStatusCodeId))
                {
                    supplieridentification.nvi_businessstatuscodeId = businestypecodes[CSDAccountInfo.BusinessStatusCodeId];
                }
                supplieridentification.nvi_CertificateSignedBy = !string.IsNullOrEmpty(CSDAccountInfo.CertificateSignedBy) ? CSDAccountInfo.CertificateSignedBy : string.Empty;
                supplieridentification.nvi_CertificateSignDate = !string.IsNullOrEmpty(CSDAccountInfo.CertificateSignDate) ? CSDAccountInfo.CertificateSignDate : string.Empty;
                supplieridentification.nvi_CountryOfOriginCode = CSDAccountInfo.CountryOfOriginCodeId;

                if (!string.IsNullOrEmpty(CSDAccountInfo.CountryOfOriginCodeId) && countries.ContainsKey(CSDAccountInfo.CountryOfOriginCodeId))
                {
                    supplieridentification.nvi_countryoforigincodeId = countries[CSDAccountInfo.CountryOfOriginCodeId];
                }
                supplieridentification.nvi_foreigncompanyregistrationnumber = !string.IsNullOrEmpty(CSDAccountInfo.ForeignCompanyRegistrationNumber) ? CSDAccountInfo.ForeignCompanyRegistrationNumber : string.Empty;
                supplieridentification.nvi_foreignidnumber = !string.IsNullOrEmpty(CSDAccountInfo.ForeignIdNumber) ? CSDAccountInfo.ForeignIdNumber : string.Empty;
                supplieridentification.nvi_foreignpassportnumber = CSDAccountInfo.ForeignPassportNumber;
                supplieridentification.nvi_foreigntrustregistrationnumber = !string.IsNullOrEmpty(CSDAccountInfo.ForeignTrustRegistrationNumber) ? CSDAccountInfo.ForeignTrustRegistrationNumber : string.Empty;

                if (!string.IsNullOrEmpty(CSDAccountInfo.GovernmentTypeCodeId) && governmentTypeCodes.ContainsKey(CSDAccountInfo.GovernmentTypeCodeId))
                {
                    supplieridentification.nvi_governmenttypecodeId = governmentTypeCodes[CSDAccountInfo.GovernmentTypeCodeId];
                }

                supplieridentification.nvi_idtypecode = CSDAccountInfo.IdTypeCodeId;

                if (!string.IsNullOrEmpty(CSDAccountInfo.IdTypeCodeId) && idtypecodes.ContainsKey(CSDAccountInfo.IdTypeCodeId))
                {
                    supplieridentification.nvi_idtypecodeId = idtypecodes[CSDAccountInfo.IdTypeCodeId];
                }
                supplieridentification.nvi_SupplierInactiveDate = CSDAccountInfo.InactiveDate;
                supplieridentification.nvi_SupplierInactiveReason = CSDAccountInfo.InactiveReason;
                supplieridentification.nvi_IncomeTaxNumber = !string.IsNullOrEmpty(CSDAccountInfo.IncomeTaxNumber) ? CSDAccountInfo.IncomeTaxNumber : string.Empty;
                supplieridentification["nvi_irbaauditorcode"] = CSDAccountInfo.IrbaRegisteredAuditorCode;
                supplieridentification.nvi_IsAcceptedUnderstandAffidavid = CSDAccountInfo.IsAcceptedUnderStandAffidavid != null ? CSDAccountInfo.IsAcceptedUnderStandAffidavid : null;
                supplieridentification.nvi_IsActive = CSDAccountInfo.IsActive != null ? CSDAccountInfo.IsActive : null;

                if (supplieridentification.nvi_IsActive.HasValue && supplieridentification.nvi_IsActive == false)
                {
                    supplieridentification["new_status"] = new OptionSetValue(3);
                }

                supplieridentification["new_directorownerstateemployed"] = CSDAccountInfo.ContainsStateEmployedDirector;

                supplieridentification.nvi_IsListedOnStockExchange = CSDAccountInfo.IsListedOnStockExchange != null ? CSDAccountInfo.IsListedOnStockExchange : null;
                supplieridentification.nvi_IsOwnedByNaturalSAPerson = CSDAccountInfo.IsOwnedByNaturalSAPerson != null ? CSDAccountInfo.IsOwnedByNaturalSAPerson : null;
                supplieridentification.nvi_IsPINProvided = CSDAccountInfo.IsPinProvided != null ? CSDAccountInfo.IsPinProvided : null;
                supplieridentification.nvi_IsRegistered = CSDAccountInfo.IsRegistered != null ? CSDAccountInfo.IsRegistered : null;
                supplieridentification.nvi_IsValidCertificate = CSDAccountInfo.IsValidCertificate != null ? CSDAccountInfo.IsValidCertificate : null;
                supplieridentification.nvi_IsVatVendor = CSDAccountInfo.IsVatVendor != null ? CSDAccountInfo.IsVatVendor : null;
                supplieridentification.nvi_lastdatemodified = CSDAccountInfo.LastDateModified;// DateTime.Now.ToLocalTime();
                supplieridentification.nvi_nonprofitorganisationnumber = !string.IsNullOrEmpty(CSDAccountInfo.NonProfitOrganisationNumber) ? CSDAccountInfo.NonProfitOrganisationNumber.ToString() : string.Empty;
                supplieridentification.nvi_OoSIDNumber = !string.IsNullOrEmpty(CSDAccountInfo.OosIdNumber) ? CSDAccountInfo.OosIdNumber : string.Empty;
                supplieridentification.nvi_PAYENumber = !string.IsNullOrEmpty(CSDAccountInfo.PayeNumber) ? CSDAccountInfo.PayeNumber : string.Empty;
                supplieridentification.nvi_sacompanynumber = !string.IsNullOrEmpty(CSDAccountInfo.SACompanyNumber) ? CSDAccountInfo.SACompanyNumber : string.Empty;
                supplieridentification.nvi_SANASAccreditedAgencyCode = !string.IsNullOrEmpty(CSDAccountInfo.SanasAccreditedAgencyCode) ? CSDAccountInfo.SanasAccreditedAgencyCode : string.Empty;
                supplieridentification.nvi_satrustreistrationnumber = !string.IsNullOrEmpty(CSDAccountInfo.SATrustReistratioNnumber) ? CSDAccountInfo.SATrustReistratioNnumber : string.Empty;
                supplieridentification.nvi_supplierstatecode = CSDAccountInfo.SupplierStateCode ?? string.Empty;

                supplieridentification.nvi_SupplierFlagDescription = !string.IsNullOrEmpty(CSDAccountInfo.SupplierFlagDescription) ? CSDAccountInfo.SupplierFlagDescription : string.Empty;
                supplieridentification.nvi_SupplierFlagDetails = !string.IsNullOrEmpty(CSDAccountInfo.SupplierFlagDetails) ? CSDAccountInfo.SupplierFlagDetails : string.Empty;

                supplieridentification.nvi_SupplierFlagLastVerificationdate = !string.IsNullOrEmpty(CSDAccountInfo.SupplierFlagLastVerificationDate) ? DateTime.Parse(CSDAccountInfo.SupplierFlagLastVerificationDate) : (DateTime?)null;
                supplieridentification.nvi_SupplierFlagType = !string.IsNullOrEmpty(CSDAccountInfo.SupplierFlagType) ? CSDAccountInfo.SupplierFlagType : string.Empty;
                supplieridentification.nvi_supplierflagvalueo = CSDAccountInfo.SupplierFlagvalueo != null ? CSDAccountInfo.SupplierFlagvalueo : null;

                supplieridentification.nvi_uniqueregistrationreferencenumber = !string.IsNullOrEmpty(CSDAccountInfo.UniqueRegistrationReferencenNumber) ? CSDAccountInfo.UniqueRegistrationReferencenNumber : string.Empty;

                supplieridentification.nvi_NameAndSurname = CSDAccountInfo.ContactFullName;
                supplieridentification.EMailAddress1 = CSDAccountInfo.ContactEmail;
                supplieridentification["nvi_cellphone"] = CSDAccountInfo.ContactCellPhone;
                supplieridentification.new_VATNumbertxt = CSDAccountInfo.VATNumber;
                supplieridentification.nvi_LastVerification = CSDAccountInfo.TaxVerificationDate;

                //Supplier Flag Information

                supplieridentification.nvi_workpermitnumber = !string.IsNullOrEmpty(CSDAccountInfo.WorkPermitNumber) ? CSDAccountInfo.WorkPermitNumber : string.Empty;

                //Tax information
                supplieridentification.nvi_ValidationResponse = !string.IsNullOrEmpty(CSDAccountInfo.ValidationResponse) ? CSDAccountInfo.ValidationResponse : string.Empty;

                supplieridentification["nvi_csdeditdate"] = CSDAccountInfo.EditDate.HasValue ? CSDAccountInfo.EditDate : null;

                if (!string.IsNullOrEmpty(CSDAccountInfo.SupplierTypeCode) && supplierTypes.ContainsKey(CSDAccountInfo.SupplierTypeCode))
                {
                    supplieridentification[ "nvi_suppliertypeid"] = supplierTypes[CSDAccountInfo.SupplierTypeCode]; 
                }
                if (!string.IsNullOrEmpty(CSDAccountInfo.SupplierSubTypeCode) && supplierSubTypes.ContainsKey(CSDAccountInfo.SupplierSubTypeCode))
                {
                    supplieridentification["nvi_suppliersubtypeid"] = supplierSubTypes[CSDAccountInfo.SupplierSubTypeCode]; 
                }

                return supplieridentification;
            }
            catch (Exception e)
            {
                stats.mappingFailures.Add(new ErrorResult
                {
                    CsdUniqueReference = CSDAccountInfo.CSDSupplierNr,
                    Identifier = CSDAccountInfo.UniqueRegistrationReferencenNumber,
                    OperationType = OperationType.Mapping,
                    RecordType = ImportType.supplier.ToString(),
                    Exception = e
                });
                return null;
            }
        }

        private OptionSetValue GetBbbeeStatusLevel(string bbbeeStatusLevel)
        {
            if (string.IsNullOrEmpty(bbbeeStatusLevel) || string.IsNullOrWhiteSpace(bbbeeStatusLevel))
            {
                return null;
            }

            var optionSetValue = GetOptionsSetValueForLabel(service, "account", "new_bbbeestatuslevel", bbbeeStatusLevel);

            return optionSetValue.HasValue ? new OptionSetValue(optionSetValue.Value) : null;
        }

        private OptionSetValue GetBbbeeCertificateType(string bbbeeCertificateType)
        {
            if (string.IsNullOrEmpty(bbbeeCertificateType) || string.IsNullOrWhiteSpace(bbbeeCertificateType))
            {
                return null;
            }

            var intValue = int.Parse(bbbeeCertificateType);

            return new OptionSetValue(intValue);
        }

        private OptionMetadata[] GetOptionSetValues(IOrganizationService service, string entityName, string attributeName)
        {

            RetrieveAttributeRequest retrieveAttributeRequest = new
            RetrieveAttributeRequest
            {
                EntityLogicalName = entityName,
                LogicalName = attributeName,
                RetrieveAsIfPublished = true
            };
            // Execute the request.
            RetrieveAttributeResponse retrieveAttributeResponse = (RetrieveAttributeResponse)service.Execute(retrieveAttributeRequest);
            // Access the retrieved attribute.
            Microsoft.Xrm.Sdk.Metadata.PicklistAttributeMetadata retrievedPicklistAttributeMetadata = (Microsoft.Xrm.Sdk.Metadata.PicklistAttributeMetadata)
            retrieveAttributeResponse.AttributeMetadata;// Get the current options list for the retrieved attribute.
            OptionMetadata[] optionList = retrievedPicklistAttributeMetadata.OptionSet.Options.ToArray();
            return optionList;
        }

        private int? GetOptionsSetValueForLabel(IOrganizationService service, string entityName, string attributeName, string selectedLabel)
        {
            int? selectedOptionValue = null;
            foreach (OptionMetadata oMD in bbeeStatusOptions)
            {
                if (oMD.Label.LocalizedLabels[0].Label.ToString().ToLower() == selectedLabel.ToLower())
                {
                    selectedOptionValue = oMD.Value.Value;
                    break;
                }
            }
            return selectedOptionValue;
        }

        public EntityReference GetIdTypeReference(string idTypeCodeId)
        {
            if (string.IsNullOrEmpty(idTypeCodeId))
            {
                return null;
            }

            var idTypeQuery = new QueryExpression
            {
                EntityName = "nvi_idtypeid",
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.Equal, idTypeCodeId)
                    }
                }
            };

            var idTypes = service.RetrieveMultiple(idTypeQuery).Entities.ToList();

            var idTypeReference = idTypes.Count > 0 ? idTypes.FirstOrDefault().ToEntityReference() : null;

            return idTypeReference;
        }

        public EntityReference GetGovernmentTypeReference(string governmentTypeCodeId)
        {
            if (string.IsNullOrEmpty(governmentTypeCodeId))
            {
                return null;
            }

            var governmentTypeQuery = new QueryExpression
            {
                EntityName = "nvi_governmenttypecode",
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.Equal, governmentTypeCodeId)
                    }
                }
            };

            var governmentTypes = service.RetrieveMultiple(governmentTypeQuery).Entities.ToList();

            var governmentTypeReference = governmentTypes.Count > 0 ? governmentTypes.FirstOrDefault().ToEntityReference() : null;

            return governmentTypeReference;
        }

        public EntityReference GetCountryOfOriginReference(string countryOfOriginCodeId)
        {
            var countryOfOriginTypeQuery = new QueryExpression
            {
                EntityName = "nvi_countryoforigin",
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.Equal, countryOfOriginCodeId)
                    }
                }
            };

            var countriesOfOrigin = service.RetrieveMultiple(countryOfOriginTypeQuery).Entities.ToList();

            var countryOfOriginTypeReference = countriesOfOrigin.Count > 0 ? countriesOfOrigin.FirstOrDefault().ToEntityReference() : null;

            return countryOfOriginTypeReference; ;
        }

        public EntityReference GetBusinessStatusCodeReference(string businessStatusCodeId)
        {
            if (string.IsNullOrEmpty(businessStatusCodeId))
            {
                return null;
            }

            var businessStatusCodeQuery = new QueryExpression
            {
                EntityName = "nvi_businessstatuscode",
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_code", ConditionOperator.Equal, businessStatusCodeId)
                    }
                }
            };

            var businessStatusCodes = service.RetrieveMultiple(businessStatusCodeQuery).Entities.ToList();

            var businessStatusCodeReference = businessStatusCodes.Count > 0 ? businessStatusCodes.FirstOrDefault().ToEntityReference() : null;

            return businessStatusCodeReference; 
        }

        public EntityReference GetRecordTypeCodeOnCRMByCSDTypeCode(string code, string entityname)
        {
            EntityReference entityresult = new EntityReference(); //Object used to map lookup fields
            QueryExpression query = new QueryExpression(entityname);
            query.ColumnSet = new ColumnSet(true); //The table only has small data set
            query.Criteria.AddCondition("nvi_code", ConditionOperator.Equal, code);
            EntityCollection results = service.RetrieveMultiple(query);

            return entityresult = (results != null) && (results.Entities.Count > 0) ? results.Entities[0].ToEntityReference() : new EntityReference();
        }

        public void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage)
        {
            SqlCommand sqlCmd = new SqlCommand("uspSaveErrorDetail", sqlConn);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.Add("@tblname", SqlDbType.NVarChar).Value = tblName;
            sqlCmd.Parameters.Add("@SupplierNumber", SqlDbType.NVarChar).Value = supplierNumber;
            sqlCmd.Parameters.Add("@Identifier", SqlDbType.UniqueIdentifier).Value = identifier;
            sqlCmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar).Value = transactionType;
            sqlCmd.Parameters.Add("@createdon", SqlDbType.DateTime).Value = DateTime.Now;
            sqlCmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = errorMessage;
            sqlCmd.ExecuteNonQuery();
        }

        public void CreateNew(Bindings.Account supplerAccountGroup)
        {
            

            var createReq = new CreateRequest
            {
                Target = supplerAccountGroup
            };

            createRequests.Add(createReq);
        }

        public void UpdateExisting(List<Bindings.Account> supplierAccounts, Bindings.Account supplierAccount)
        {
            foreach (Bindings.Account entitysupplierAccounts in supplierAccounts)
            {
                var existingId = entitysupplierAccounts.Id;

                Bindings.Account uEntitySupplierAccount = supplierAccount;
                uEntitySupplierAccount.Id = existingId;
                uEntitySupplierAccount.AccountId = existingId;

                var updateRequest = new UpdateRequest
                {
                    Target = uEntitySupplierAccount
                };

                updateRequests.Add(updateRequest);
            }
        }

        public List<Bindings.Account> CheckIfSupplierIdentificationExists(string SupplierNumber)
        { 

            var matchingSuppliers = groupedSuppliers[SupplierNumber];

            var existingSuppliers = matchingSuppliers.Select(m => new Account() { Id = m, AccountId = m }).ToList();

            return existingSuppliers;
        }
    }
}
