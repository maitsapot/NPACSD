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
    public class ContactRepository: BaseRepository, IContactRepository
    {
        List<KeyValuePair<string, Guid>> existingContacts = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedContacts;
        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;
        Dictionary<string, EntityReference> idtypecodes = new Dictionary<string, EntityReference>();

        public ContactRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Contact Repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.contact.ToString();
                stats = new RepoStatistics(importType);

                SetDateConfig();

                idtypecodes = GetIdTypeCodes();

                existingSuppliers = GetExistingSupplierWithUniqueReferenceNumbers();
                groupedSuppliers = existingSuppliers.ToLookup(a => a.Key, a => a.Value);

                existingContacts = GetExistingContacts();
                groupedContacts = existingContacts.ToLookup(a => a.Key, a => a.Value);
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
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_contactdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_contactstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_contactdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_contactenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<Contact> FilterByDates(List<Contact> crmContacts)
        {
            crmContacts = crmContacts
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatedmodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatedmodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmContacts.Count} using dates");

            return crmContacts;
        }

        public async Task ImportContacts()
        {
            try
            {
                Trace.WriteLine("Fetching Contacts from CSD Database");
                var csdContacts = csdDatabase.uspGetContact().ToList();
                stats.totalRecords = csdContacts.Count;
                Trace.WriteLine($"{csdContacts.Count} contacts retrieved");

                Trace.WriteLine($"Mapping to local SupplierContact objects");
                List<Objects.SupplierContact> supplierContacts = MapStoredProcResultToSupplierContacts(csdContacts);

                int total = supplierContacts.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<Contact> crmContacts = supplierContacts.Select((c, index) => SetsuppliercontactInformation(c, index, total)).ToList();

                crmContacts = crmContacts.Where(c => c != null).ToList();
                
                stats.mappingSuccessCount = crmContacts.Count;

                Trace.WriteLine($"{stats.mappingSuccessCount} mapped successfully");

                crmContacts = FilterByDates(crmContacts);

                stats.excludedByDate = stats.mappingSuccessCount - crmContacts.Count;

                Trace.WriteLine($"{stats.excludedByDate} excluded by dates");

                crmContacts.ForEach(contact =>
                {
                    var existingContactsById = CheckIfSupplierContactExistFromCRM((string)contact["nvi_csdcontactid"]);
                    if (existingContactsById.Count > 0)
                    {
                        UpdateExistingSupplierContacts(contact, existingContactsById);
                    }
                    else
                    {
                        CreateNew(contact);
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
                        new ConditionExpression("nvi_code", ConditionOperator.NotNull),
                        new ConditionExpression("nvi_code", ConditionOperator.NotEqual, string.Empty)
                    }
                },
                Distinct = true
            };

            var idTypes = service.RetrieveMultiple(idTypeQuery).Entities.ToList().ToDictionary(x => x["nvi_code"] as string, x => x.ToEntityReference());

            Trace.WriteLine("Id Type Lookups cached");

            return idtypecodes;

        }

        private List<Objects.SupplierContact> MapStoredProcResultToSupplierContacts(List<uspGetContact_Result> csdContacts)
        {
            List<Objects.SupplierContact> contacts = new List<Objects.SupplierContact>();

            foreach (var cSDSupplierContact in csdContacts)
            {
                try
                {
                    Objects.SupplierContact supplierContact = new Objects.SupplierContact();

                    supplierContact.ContactId = cSDSupplierContact.ContactID;
                    supplierContact.ContactIdName = cSDSupplierContact.ContactID;
                    supplierContact.DoNotEmail = string.IsNullOrEmpty(cSDSupplierContact.PreferEmail) ? false : (cSDSupplierContact.PreferEmail.Equals("1") || cSDSupplierContact.PreferEmail.Equals("true"));
                    supplierContact.DoNotFax = string.IsNullOrEmpty(cSDSupplierContact.PreferFax) ? false : (cSDSupplierContact.PreferFax.Equals("1") || cSDSupplierContact.PreferFax.Equals("true"));
                    supplierContact.DoNotPhone = string.IsNullOrEmpty(cSDSupplierContact.PreferTelephone) ? false : (cSDSupplierContact.PreferTelephone.Equals("1") || cSDSupplierContact.PreferTelephone.Equals("true"));
                    supplierContact.EmailAddress1 = cSDSupplierContact.EmailAddress;
                    supplierContact.Fax = cSDSupplierContact.FaxNumber;
                    supplierContact.FirstName = cSDSupplierContact.Name;
                    supplierContact.ForeignIdNo = cSDSupplierContact.ForeignIDNumber;
                    supplierContact.ForeignPassportNumber = cSDSupplierContact.ForeignPassportNumber;
                    supplierContact.IdentificationNumber = cSDSupplierContact.SAIDNumber;
                    supplierContact.IdentificationTypeId = string.IsNullOrEmpty(cSDSupplierContact.IdentificationTypeCode) ? (int?)null : int.Parse(cSDSupplierContact.IdentificationTypeCode);
                    supplierContact.IsPreferred = GetBooleanFromString(cSDSupplierContact.IsPreferred);
                    supplierContact.LastDateModified = cSDSupplierContact.LastDateModified;
                    supplierContact.LastName = cSDSupplierContact.Surname;
                    supplierContact.MobilePhone = cSDSupplierContact.CellphoneNumber;
                    supplierContact.SAIdNumber = cSDSupplierContact.SAIDNumber;
                    supplierContact.SupplierContactId = cSDSupplierContact.SupplierContactID;
                    supplierContact.Telephone1 = cSDSupplierContact.TelephoneNumber;
                    supplierContact.UniqueRegistrationReferenceNumber = cSDSupplierContact.UniqueRegistrationReferenceNumber;
                    supplierContact.WebsiteUrl = cSDSupplierContact.WebsiteAddress;
                    supplierContact.WorkPermitNumber = cSDSupplierContact.WorkPermitNumber;
                    

                    contacts.Add(supplierContact);
                }
                catch (Exception ex)
                {
                    insertFailures.Add($"{ex.Message} {ex.StackTrace}");
                }
            }

            return contacts;
        }

        private bool? GetBooleanFromString(string boolString)
        {
            if (string.IsNullOrEmpty(boolString))
            {
                return null;
            }

            if (boolString.ToLower() == "true")
            {
                return true;
            }

            if (boolString.ToLower() == "false")
            {
                return false;
            }

            return null;
        }

        private List<KeyValuePair<string, Guid>> GetExistingContacts()
        {
            Trace.WriteLine("Fetching existing supplier contacts");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingContactsv2().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_csdcontactid, e.contactid)).ToList();
        }


        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }


        public Bindings.Contact SetsuppliercontactInformation(Objects.SupplierContact CSDSupplierContact, int index, int total)
        {
            string trace = string.Empty;
            try
            {
                if (index % 10000 == 0)
                {
                    Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
                }

                Bindings.Contact suppliercontact = new Contact();

                EntityReference supplier = !string.IsNullOrEmpty(CSDSupplierContact.UniqueRegistrationReferenceNumber) ? GetSupplierEntityOnCRM(CSDSupplierContact.UniqueRegistrationReferenceNumber) : null;
                trace = "supplier";
                //Link Commodity Group to Supplier 
                if (supplier != null)
                {
                    suppliercontact.ParentCustomerId = supplier;
                }

                trace = "donot";
                suppliercontact.DoNotEMail = CSDSupplierContact.DoNotEmail;
                suppliercontact.DoNotPhone = CSDSupplierContact.DoNotPhone;
                suppliercontact.DoNotFax = CSDSupplierContact.DoNotFax;
                trace = "email and fax";
                suppliercontact.EMailAddress1 = CSDSupplierContact.EmailAddress1;
                suppliercontact.Fax = CSDSupplierContact.Fax;
                trace = "names";
                suppliercontact.FirstName = CSDSupplierContact.FirstName;
                suppliercontact.LastName = CSDSupplierContact.LastName;
                trace = "phone";
                suppliercontact.MobilePhone = CSDSupplierContact.MobilePhone;
                suppliercontact.Telephone1 = CSDSupplierContact.Telephone1;
                trace = "contact";
                suppliercontact["nvi_csdcontactid"] = CSDSupplierContact.ContactId;
                suppliercontact.nvi_contactidname = CSDSupplierContact.ContactIdName;
                suppliercontact.nvi_suppliercontactid = CSDSupplierContact.SupplierContactId;
                trace = "id and passport";
                suppliercontact["nvi_foreignidno"] = CSDSupplierContact.ForeignIdNo;
                suppliercontact["nvi_foreignpassportnumber"] = CSDSupplierContact.ForeignPassportNumber;
                suppliercontact.nvi_identificationnumber = CSDSupplierContact.IdentificationNumber;
                suppliercontact.nvi_SAIDNumber = CSDSupplierContact.SAIdNumber;
                trace = "last modified";
                suppliercontact.nvi_lastdatedmodified = CSDSupplierContact.LastDateModified;
                suppliercontact.nvi_IsPreferred = CSDSupplierContact.IsPreferred;
                trace = "work permit";
                suppliercontact.nvi_WorkPermitNumber = CSDSupplierContact.WorkPermitNumber;
                trace = "ref no";
                suppliercontact.nvi_uniqueregistrationreferencenumber = CSDSupplierContact.UniqueRegistrationReferenceNumber;
                trace = "website";
                suppliercontact.WebSiteUrl = CSDSupplierContact.WebsiteUrl;


                return suppliercontact;
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return null;
            }
        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            var matchingSuppliers = groupedSuppliers[uniqueRegistrationReferenceNumber];

            if (matchingSuppliers.Count() == 0)
            {
                return null;
            }

            var existingSuppliersByRef = matchingSuppliers.Select(s => new Account() { Id = s, AccountId = s }).ToList();

            var supplierRef = existingSuppliersByRef.FirstOrDefault();

            return supplierRef.ToEntityReference();
        }

        public EntityReference GetIdTypeCode(int? identificationTypeCode)
        {
            try
            {
                var idTypeCodeString = identificationTypeCode != null ? identificationTypeCode.ToString() : null;

                if (string.IsNullOrEmpty(idTypeCodeString))
                {
                    return null;
                }

                var idType = idtypecodes[idTypeCodeString];

                return idType;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{identificationTypeCode} - {ex.Message} - Error retrieving id type code", ex);
            }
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

        public void updateMDDirectorDetails(SqlConnection sqlConn, Guid CRMDirectorId, string DirectorID)
        {
            SqlCommand sqlCmd = new SqlCommand("uspSaveMDDirectorDetails", sqlConn);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.Add("@CRMDirectorID", SqlDbType.UniqueIdentifier).Value = CRMDirectorId;
            sqlCmd.Parameters.Add("@DirectorCode", SqlDbType.Int).Value = DirectorID;
            sqlCmd.ExecuteNonQuery();
        }

        public List<Bindings.Contact> CheckIfSupplierContactExistFromCRM(string ContactId)
        {
            if (string.IsNullOrEmpty(ContactId) || string.IsNullOrWhiteSpace(ContactId))
            {
                return new List<Contact>();
            }

            var matchingContacts = groupedContacts[ContactId];

            var existingContactsById = matchingContacts.Select(c => new Contact() { Id = c, ContactId = c }).ToList();

            return existingContactsById;
        }

        public void UpdateExistingSupplierContacts(Bindings.Contact suppliercontact, List<Bindings.Contact> contactExist)
        {
            foreach (Bindings.Contact contact in contactExist)
            {
                var existingId = contact.Id;

                var updateContact = contact;
                updateContact.Id = existingId;
                updateContact.ContactId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateContact
                };

                updateRequests.Add(updateReq);
            }
        }

        public void CreateNew(Bindings.Contact suppliercontact)
        {
            var createReq = new CreateRequest
            {
                Target = suppliercontact
            };

            createRequests.Add(createReq);
        }
    }
}
