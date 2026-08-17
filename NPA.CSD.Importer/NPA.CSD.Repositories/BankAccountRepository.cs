using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Objects;
using Task = System.Threading.Tasks.Task;

namespace NPA.CSD.Repositories
{
    public class BankAccountRepository: BaseRepository,IBankAccountRepository
    {
        Dictionary<string, EntityReference> bankAccountStatuses = new Dictionary<string, EntityReference>();
        List<KeyValuePair<string, Guid>> existingBankAccounts = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedBankAccounts;
        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;

        public BankAccountRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Back Account Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.bankaccount.ToString();
                stats = new RepoStatistics(importType);

                SetDateConfig();

                bankAccountStatuses = GetBankAccountStatuses();

                existingBankAccounts = GetExistingBankAccounts();
                groupedBankAccounts = existingBankAccounts.ToLookup(a => a.Key, a => a.Value);

                existingSuppliers = GetExistingSupplierWithUniqueReferenceNumbers();
                groupedSuppliers = existingSuppliers.ToLookup(a => a.Key, a => a.Value);
            }
            catch (Exception ex)
            {
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private void SetDateConfig()
        {
            var dateConfig = GetImportDateConfiguration(service);
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_bankaccountdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_bankaccountstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_bankaccountdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_bankaccountenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<nvi_bankaccount> FilterByDates(List<nvi_bankaccount> crmBankAccounts)
        {
            crmBankAccounts = crmBankAccounts
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_editdate") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_editdate") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmBankAccounts.Count} using dates");

            return crmBankAccounts;
        }

        private Dictionary<string, EntityReference> GetBankAccountStatuses()
        {
            var bankAccountStatusQuery = new QueryExpression
            {
                EntityName = "nvi_bankaccountstatus",
                ColumnSet = new ColumnSet("nvi_eventcode", "nvi_bankaccountstatusid"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("nvi_eventcode", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_eventcode", ConditionOperator.NotEqual, string.Empty)
                    }
                },
                Distinct = true
            };

            var bankAccountStatuses = service.RetrieveMultiple(bankAccountStatusQuery).Entities.ToList().ToDictionary(x => x["nvi_eventcode"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Bank Account Statuses Lookups cached");

            return bankAccountStatuses;
        }

        public async Task ImportBankAccounts()
        {
            try
            {
                Trace.WriteLine("Fetching Bank Accounts from CSD Database");
                var csdBankAccounts = csdDatabase.uspGetSupplierBankAccountInfo().ToList();
                stats.totalRecords = csdBankAccounts.Count;
                Trace.WriteLine($"{stats.totalRecords} bank accounts retrieved");

                Trace.WriteLine($"Mapping to local BankAccount objects");
                List<Objects.SupplierBankAccount> supplierBankAccounts = MapStoredProcResultToSupplierBankAccounts(csdBankAccounts);

                int total = supplierBankAccounts.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_bankaccount> crmBankAccounts = supplierBankAccounts.Select((b, index) => SetSupplierBankAccountInfo(b, index, total)).ToList();

                crmBankAccounts = crmBankAccounts.Where(b => b != null).ToList();
                
                stats.mappingSuccessCount = crmBankAccounts.Count;

                crmBankAccounts = FilterByDates(crmBankAccounts);

                stats.excludedByDate = stats.mappingSuccessCount - crmBankAccounts.Count;

                crmBankAccounts.ForEach(bankAccount =>
                {
                    var existingBankAccountsById = CheckIfSupplierBankAccountExistInCRM(bankAccount.nvi_CsdBankAccountId);

                    if (existingBankAccountsById.Count > 0)
                    {
                        UpdateExistingSupplierBankAccounts(bankAccount, existingBankAccountsById);
                    }
                    else
                    {
                        CreateNew(bankAccount);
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
                FailureNotification(importType, ex.Message, ex.StackTrace, ex.ToString());
                throw ex;
            }
        }

        private List<Objects.SupplierBankAccount> MapStoredProcResultToSupplierBankAccounts(List<uspGetSupplierBankAccountInfo_Result> csdBankAccounts)
        {
            List<Objects.SupplierBankAccount> bankAccounts = new List<Objects.SupplierBankAccount>();

            foreach (var cSDSupplierBankAccount in csdBankAccounts)
            {
                Objects.SupplierBankAccount supplierBankAccount = new Objects.SupplierBankAccount();

                supplierBankAccount.AccountHolder = cSDSupplierBankAccount.AccountHolder;
                supplierBankAccount.AddressLine1 = cSDSupplierBankAccount.AddressLine1;
                supplierBankAccount.AddressLine2 = cSDSupplierBankAccount.AddressLine2;
                supplierBankAccount.AccountNumber = cSDSupplierBankAccount.AccountNumber;
                supplierBankAccount.BankAccountCode = cSDSupplierBankAccount.BankAccountID;
                supplierBankAccount.BankAccountId = cSDSupplierBankAccount.BankAccountID;
                supplierBankAccount.BankAccountStatusCode = cSDSupplierBankAccount.BankAccountStatusCode;
                supplierBankAccount.BankAccountTypeCode = CheckNullableInt(cSDSupplierBankAccount.BankAccountTypeCode);
                supplierBankAccount.BankAccountVerificationDate = cSDSupplierBankAccount.BankAccountVerificationDate;
                supplierBankAccount.BankCode = cSDSupplierBankAccount.BankCode;
                supplierBankAccount.BankName = cSDSupplierBankAccount.BankName;
                supplierBankAccount.BranchName = cSDSupplierBankAccount.BranchName;
                supplierBankAccount.BranchNumber = cSDSupplierBankAccount.BranchNumber;
                supplierBankAccount.CountryCode = cSDSupplierBankAccount.CountryCode;
                supplierBankAccount.CreatedDate = CheckNullableDateTime(cSDSupplierBankAccount.CreatedDate);
                supplierBankAccount.EditDate = CheckNullableDateTime(cSDSupplierBankAccount.EditDate);
                supplierBankAccount.FirstName = cSDSupplierBankAccount.FirstName;
                supplierBankAccount.IsActive = string.IsNullOrEmpty(cSDSupplierBankAccount.IsActive) ? false : (cSDSupplierBankAccount.IsActive.Equals("1") || cSDSupplierBankAccount.IsActive.Equals("true"));
                supplierBankAccount.IsForeignBankAccount = string.IsNullOrEmpty(cSDSupplierBankAccount.IsForeignBankAccount) ? false : (cSDSupplierBankAccount.IsForeignBankAccount.Equals("1") || cSDSupplierBankAccount.IsForeignBankAccount.Equals("true"));       
                supplierBankAccount.IsPreferredAccount = string.IsNullOrEmpty(cSDSupplierBankAccount.IsPreferredAccount) ? false : (cSDSupplierBankAccount.IsPreferredAccount.Equals("1") || cSDSupplierBankAccount.IsPreferredAccount.Equals("true"));       
                supplierBankAccount.IsIdentifierLinkedAtBank = cSDSupplierBankAccount.IsIdentifierLinkedAtBank;
                supplierBankAccount.IsShareFundingAccount = cSDSupplierBankAccount.IsSharedFundingAccount;
                supplierBankAccount.LastDateModified = cSDSupplierBankAccount.LastDateModified;
                supplierBankAccount.LastName = cSDSupplierBankAccount.LastName;
                supplierBankAccount.Name = cSDSupplierBankAccount.BankAccountID;
                supplierBankAccount.SupplierID = Guid.Parse(cSDSupplierBankAccount.UniqueRegistrationReferenceNumber);
                supplierBankAccount.SupplierBankAccountId = cSDSupplierBankAccount.SupplierBankAccountID;
                supplierBankAccount.Title = cSDSupplierBankAccount.Title;
                supplierBankAccount.UniqueRegistrationReferenceNumber = cSDSupplierBankAccount.UniqueRegistrationReferenceNumber;
                supplierBankAccount.ZipCode = cSDSupplierBankAccount.ZipCode;
                
                bankAccounts.Add(supplierBankAccount);
            }

            return bankAccounts;
        }

        private int? CheckNullableInt(string targetInt)
        {
            if (!string.IsNullOrEmpty(targetInt))
            {
                return int.Parse(targetInt);
            }

            return null;
        }


        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }

        private List<KeyValuePair<string, Guid>> GetExistingBankAccounts()
        {Trace.WriteLine("Fetching existing bank accounts");

            
            var bankAccountsFromDb = crmDatabase.nvsp_GetExistingBankAccounts().ToList();
            Trace.WriteLine($"{bankAccountsFromDb.Count} existing bank accounts found");

            return bankAccountsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_CsdBankAccountId, e.nvi_bankaccountId)).ToList();
        }


        public List<nvi_bankaccount> CheckIfSupplierBankAccountExistInCRM(string bankaccountId)
        {
            

            var matchingBankAccounts = groupedBankAccounts[bankaccountId];

            if (matchingBankAccounts.Count() == 0)
            {
                return new List<nvi_bankaccount>();
            }

            var existingAccounts = matchingBankAccounts.Select(ba => new nvi_bankaccount() { Id = ba, nvi_bankaccountId = ba }).ToList();

            return existingAccounts;
        }

        public nvi_bankaccount SetSupplierBankAccountInfo(Objects.SupplierBankAccount cSDSupplierBankAccount, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }
            try
            {
                nvi_bankaccount bankAccount = new nvi_bankaccount();


                bankAccount.nvi_isactive = cSDSupplierBankAccount.IsActive;
                bankAccount.nvi_isforeignbankaccount = cSDSupplierBankAccount.IsForeignBankAccount;
                bankAccount.nvi_ispreferredaccount = cSDSupplierBankAccount.IsPreferredAccount;
                bankAccount.nvi_lastdatemodified = cSDSupplierBankAccount.LastDateModified;
                //Link Commodity Group to Supplier 

                if (!string.IsNullOrEmpty(cSDSupplierBankAccount.UniqueRegistrationReferenceNumber))
                {
                    bankAccount.nvi_supplierId = GetSupplierEntityOnCRM(cSDSupplierBankAccount.UniqueRegistrationReferenceNumber);
                }
                bankAccount.nvi_uniqueregistrationreferencenumber = !string.IsNullOrEmpty(cSDSupplierBankAccount.UniqueRegistrationReferenceNumber) ? cSDSupplierBankAccount.UniqueRegistrationReferenceNumber : string.Empty;

                bankAccount.nvi_AccountHolder = cSDSupplierBankAccount.AccountHolder;
                bankAccount.nvi_name = cSDSupplierBankAccount.AccountHolder;
                bankAccount.nvi_AccountNumber = cSDSupplierBankAccount.AccountNumber;

                bankAccount.nvi_AddressLine1 = cSDSupplierBankAccount.AddressLine1;
                bankAccount.nvi_AddressLine2 = cSDSupplierBankAccount.AddressLine2;

                if (!string.IsNullOrEmpty(cSDSupplierBankAccount.BankAccountStatusCode) && bankAccountStatuses.ContainsKey(cSDSupplierBankAccount.BankAccountStatusCode))
                {
                    bankAccount["nvi_bankaccountstatusid"] = bankAccountStatuses[cSDSupplierBankAccount.BankAccountStatusCode]; 
                }
                bankAccount.nvi_BankAccountStatusCode = cSDSupplierBankAccount.BankAccountStatusCode;
                bankAccount.nvi_BankAccountTypeCode = cSDSupplierBankAccount.BankAccountTypeCode != null ? cSDSupplierBankAccount.BankAccountTypeCode.ToString() : null;
                bankAccount.nvi_BankAccountVerficationDate = !string.IsNullOrEmpty(cSDSupplierBankAccount.BankAccountVerificationDate) ? DateTime.Parse(cSDSupplierBankAccount.BankAccountVerificationDate) : (DateTime?)null;
                bankAccount.nvi_BankCode = cSDSupplierBankAccount.BankCode;
                bankAccount.nvi_BankName = cSDSupplierBankAccount.BankName;
                bankAccount.nvi_BranchName = cSDSupplierBankAccount.BranchName;
                bankAccount.nvi_BranchNumber = cSDSupplierBankAccount.BranchNumber;
                bankAccount.nvi_CountryCode = cSDSupplierBankAccount.CountryCode;
                bankAccount.nvi_CreatedDate = cSDSupplierBankAccount.CreatedDate;
                bankAccount.nvi_CsdBankAccountId = cSDSupplierBankAccount.BankAccountId;
                bankAccount.nvi_EditDate = cSDSupplierBankAccount.EditDate;
                bankAccount.nvi_FirstName = cSDSupplierBankAccount.FirstName;
                bankAccount.nvi_isactive = cSDSupplierBankAccount.IsActive;
                bankAccount.nvi_isforeignbankaccount = cSDSupplierBankAccount.IsForeignBankAccount;
                bankAccount.nvi_IsIdentifierLinkedAtBank = LinkedAtBank(cSDSupplierBankAccount.IsIdentifierLinkedAtBank);
                bankAccount.nvi_ispreferredaccount = cSDSupplierBankAccount.IsPreferredAccount;
                bankAccount.nvi_IsShareFundingAccount = LinkedAtBank(cSDSupplierBankAccount.IsShareFundingAccount);
                bankAccount.nvi_lastdatemodified = cSDSupplierBankAccount.LastDateModified;
                bankAccount.nvi_LastName = cSDSupplierBankAccount.LastName;
                bankAccount.nvi_SupplierBankAccountId = cSDSupplierBankAccount.SupplierBankAccountId.ToString();
                bankAccount.nvi_Title = cSDSupplierBankAccount.Title;
                bankAccount.nvi_ZipCode = cSDSupplierBankAccount.ZipCode;
                bankAccount.nvi_bankaccountcode = cSDSupplierBankAccount.BankAccountId;

                return bankAccount;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return null;
            }
        }
        private DateTime? CheckNullableDateTime(string targetDate)
        {
            if (!string.IsNullOrEmpty(targetDate))
            {
                return DateTime.Parse(targetDate);
            }

            return null;
        }

        private OptionSetValue ConvertOptionSet(int? intValue)
        {
            if (intValue == null)
            {
                return null;
            }

            return new OptionSetValue(intValue.Value);
        }

        private OptionSetValue ConvertOptionSet(string stringValue)
        {
            if (string.IsNullOrEmpty(stringValue))
            {
                return null;
            }

            int intVal = int.Parse(stringValue);

            return new OptionSetValue(intVal);
        }

        private OptionSetValue LinkedAtBank(string linkedAtBank)
        {
            if (string.IsNullOrEmpty(linkedAtBank))
            {
                return null;
            }

            bool isLinked = bool.Parse(linkedAtBank);

            if (isLinked)
            {
                return new OptionSetValue(917450000);//Yes
            }
            else
            {
                return new OptionSetValue(917450001);//No
            }
        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            

            if (string.IsNullOrEmpty(uniqueRegistrationReferenceNumber))
            {
                return null;
            }

            var matchingSuppliers = groupedSuppliers[uniqueRegistrationReferenceNumber];

            var existingSuppliers = matchingSuppliers.Select(s => new EntityReference(Account.EntityLogicalName, s)).ToList();

            var supplierRef = existingSuppliers.FirstOrDefault();

            return supplierRef;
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

        public void CreateNew(nvi_bankaccount supplierbankaccount)
        {
            var createRequest = new CreateRequest
            {
                Target = supplierbankaccount
            };

            createRequests.Add(createRequest);
        }

        public void UpdateExistingSupplierBankAccounts(nvi_bankaccount supplierbankaccount, List<nvi_bankaccount> supplierbankaccountExist)
        {
            foreach (var existingClass in supplierbankaccountExist)
            {
                var existingId = existingClass.Id;

                nvi_bankaccount updateBankAcc = supplierbankaccount;
                updateBankAcc.Id = existingId;
                updateBankAcc.nvi_bankaccountId = existingId;

                UpdateRequest updateReq = new UpdateRequest
                {
                    Target = updateBankAcc
                };

                updateRequests.Add(updateReq);
            }
        }
    }
}
