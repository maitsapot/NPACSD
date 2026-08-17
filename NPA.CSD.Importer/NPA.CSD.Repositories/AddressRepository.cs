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
    public class AddressRepository : BaseRepository,IAddressRepository
    {
        Dictionary<string, EntityReference> countries = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> provinces = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> districts = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> municipalities = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> cities = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> suburbs = new Dictionary<string, EntityReference>();
        Dictionary<string, EntityReference> wards = new Dictionary<string, EntityReference>();

        List<KeyValuePair<string, Guid>> existingAddresses = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedAddresses;

        List<KeyValuePair<string, Guid>> existingSuppliers = new List<KeyValuePair<string, Guid>>();
        ILookup<string, Guid> groupedSuppliers;

        public AddressRepository(IOrganizationService organizationService, IImportConfiguration config) : base(config)
        {
            _config = config;
            try
            {
                Trace.WriteLine("Initializing Address repository");
                Trace.WriteLine($"{DateTime.Now}");
                service = organizationService;
                importType = ImportType.address.ToString();
                stats = new RepoStatistics(importType);
                SetDateConfig();

                countries = GetExistingCountries();
                provinces = GetExistingProvinces();
                districts = GetExistingDistricts();
                municipalities = GetExistingMunicipalities();
                cities = GetExistingCities();
                suburbs = GetExistingSuburbs();
                //wards = GetExistingWards();

                existingAddresses = GetExistingAddresses();
                groupedAddresses = existingAddresses.ToLookup(a => a.Key, a => a.Value);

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
            this.startDate = dateConfig.GetAttributeValue<bool?>("nvi_addressdefault") == true ? DateTime.Now.AddHours(-24) : (dateConfig.GetAttributeValue<DateTime?>("nvi_addressstartdate") ?? new DateTime());
            this.endDate = dateConfig.GetAttributeValue<bool?>("nvi_addressdefault") == true ? DateTime.Now : (dateConfig.GetAttributeValue<DateTime?>("nvi_addressenddate") ?? DateTime.Now);
            Trace.WriteLine(startDate, "Start Date");
            Trace.WriteLine(endDate, "End Date");
        }

        private List<nvi_adresses> FilterByDates(List<nvi_adresses> crmAddresses)
        {
            crmAddresses =  crmAddresses
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") >= this.startDate)
                                .Where(a => a.GetAttributeValue<DateTime?>("nvi_lastdatemodified") <= this.endDate)
                                .ToList();

            Trace.WriteLine($"Filtered down to {crmAddresses.Count} using dates");

            return crmAddresses;
        }

        private Dictionary<string, EntityReference> GetExistingWards()
        {
            Trace.WriteLine("Getting existing wards");
            var wardsFromDb = crmDatabase.nvsp_GetExistingWards().ToList();

            return wardsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.nvi_wardid)).ToDictionary(x => x.Key, x => new EntityReference("nvi_ward",x.Value));
        }

        private Dictionary<string, EntityReference> GetExistingSuburbs()
        {
            Trace.WriteLine("Getting existing suburbs");
            var suburbsFromDb = crmDatabase.nvsp_GetExistingSuburbs().ToList();
            
            Trace.WriteLine("Suburbs Lookups cached");
            return suburbsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.nvi_suburbid)).ToDictionary(x => x.Key, x => new EntityReference("nvi_ward",x.Value));
        }

        private Dictionary<string, EntityReference> GetExistingCities()
        {
            Trace.WriteLine("Getting existing cities");
            var citiesFromDb = crmDatabase.nvsp_GetExistingCities().ToList();
            
            Trace.WriteLine("City Lookups cached");
            return citiesFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.nvi_cityid)).ToDictionary(x => x.Key, x => new EntityReference("nvi_city",x.Value));
        }

        private Dictionary<string, EntityReference> GetExistingMunicipalities()
        {
            Trace.WriteLine("Getting existing municipalities");
            var municipalitiesFromDb = crmDatabase.nvsp_GetExistingMunicipalities().ToList();
            
            Trace.WriteLine("Municipality Lookups cached");
            return municipalitiesFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.nvi_municipalityid)).ToDictionary(x => x.Key, x => new EntityReference("nvi_municipality",x.Value));
        }

        private Dictionary<string, EntityReference> GetExistingDistricts()
        {
            Trace.WriteLine("Getting existing districts");
            var districtsFromDb = crmDatabase.nvsp_GetExistingDistricts().ToList();
            
            Trace.WriteLine("District Lookups cached");
            return districtsFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.nvi_districtid)).ToDictionary(x => x.Key, x => new EntityReference("nvi_district",x.Value));
        }

        private Dictionary<string, EntityReference> GetExistingProvinces()
        {
            Trace.WriteLine("Getting existing provinces");
            var provincesFromDb = crmDatabase.nvsp_GetExistingProvinces().ToList();
            
            Trace.WriteLine("Province Lookups cached");
            return provincesFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.new_provincesid)).ToDictionary(x => x.Key, x => new EntityReference("new_provinces",x.Value));
        }

        private Dictionary<string, EntityReference> GetExistingCountries()
        {
            Trace.WriteLine("Getting existing countries of origin");
            var countriesFromDb = crmDatabase.nvsp_GetExistingCountriesOfOrigin().ToList();
            
            Trace.WriteLine("Country of Origin Lookups cached");
            return countriesFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_code, e.nvi_countryoforiginid)).ToDictionary(x => x.Key, x => new EntityReference("nvi_countryoforigin",x.Value));
        }

        public async Task ImportAddresses()
        {
            try
            {
                Trace.WriteLine("Fetching Addresses from CSD Database");
                var csdAddresses = csdDatabase.uspGetSupplierAddress().ToList();
                stats.totalRecords = csdAddresses.Count;
                Trace.WriteLine($"{stats.totalRecords} Addreesses retrieved");

                Trace.WriteLine($"Mapping to local SupplierAddress objects");
                List<Objects.SupplierAddress> supplierAddresses = MapStoredProcResultToSupplierAddresses(csdAddresses);

                int totalToBeMapped = supplierAddresses.Count;

                Trace.WriteLine("Mapping to CRM Entities");
                List<nvi_adresses> crmAddresses = supplierAddresses.Select((s, index) => SetSupplierAddressInfo(s, index, totalToBeMapped)).ToList();

                crmAddresses = crmAddresses.Where(a => a != null).ToList();
                
                stats.mappingSuccessCount = crmAddresses.Count;

                crmAddresses = FilterByDates(crmAddresses);

                stats.excludedByDate = stats.mappingSuccessCount - crmAddresses.Count;

                crmAddresses.ForEach(address =>
                {
                    var existingCrmAddresses = CheckIfSupplierAddressExistInCRM(address.nvi_supplieraddressId);

                    if (existingCrmAddresses.Count > 0)
                    {
                        UpdateExisting(existingCrmAddresses, address);
                    }
                    else
                    {
                        CreateNew(address);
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

        public void CreateNew(nvi_adresses address)
        {
            var createReq = new CreateRequest
            {
                Target = address
            };

            createRequests.Add(createReq);
        }

        private List<Objects.SupplierAddress> MapStoredProcResultToSupplierAddresses(List<uspGetSupplierAddress_Result> csdAddresses)
        {
            var addresses = new List<Objects.SupplierAddress>();

            foreach (var cSDSupplierAddress in csdAddresses)
            {
                Objects.SupplierAddress supplierAddress = new Objects.SupplierAddress
                {
                    AddressId = cSDSupplierAddress.UniqueRegistrationReferenceNumber,
                    AddressLine1 = cSDSupplierAddress.AddressLine1,
                    AddressLine2 = cSDSupplierAddress.AddresLine2,
                    AddressTypeCodeo = cSDSupplierAddress.AddressTypeCode,
                    CityCode = cSDSupplierAddress.CityCode,
                    CountryCode = cSDSupplierAddress.CountryCode,

                    DistrictCode = cSDSupplierAddress.DistrictCode,
                    EditDate = string.IsNullOrEmpty(cSDSupplierAddress.EditDate) ? (DateTime?)null : (DateTime?)DateTime.Parse(cSDSupplierAddress.EditDate),
                    IsActive = string.IsNullOrEmpty(cSDSupplierAddress.IsActive) ? null : (bool?)(cSDSupplierAddress.IsActive.Equals("1") || cSDSupplierAddress.IsActive.Equals("true")),
                    IsDeliveryAddress = string.IsNullOrEmpty(cSDSupplierAddress.IsDeliveryAddress) ? null : (bool?)(cSDSupplierAddress.IsDeliveryAddress.Equals("1") || cSDSupplierAddress.IsDeliveryAddress.Equals("true")),
                    IsPaymentAddress = string.IsNullOrEmpty(cSDSupplierAddress.IsPaymentAddress) ? null : (bool?)(cSDSupplierAddress.IsPaymentAddress.Equals("1") || cSDSupplierAddress.IsPaymentAddress.Equals("true")),
                    IsPhysicalAddress = string.IsNullOrEmpty(cSDSupplierAddress.IsPhysicalAddress) ? null : (bool?)(cSDSupplierAddress.IsPhysicalAddress.Equals("1") || cSDSupplierAddress.IsPhysicalAddress.Equals("true")),
                    IsPostalAddress = string.IsNullOrEmpty(cSDSupplierAddress.IsPostalAddress) ? null : (bool?)(cSDSupplierAddress.IsPostalAddress.Equals("1") || cSDSupplierAddress.IsPostalAddress.Equals("true")),
                    IsPreferred = string.IsNullOrEmpty(cSDSupplierAddress.IsPreferred) ? null : (bool?)(cSDSupplierAddress.IsPreferred.Equals("1") || cSDSupplierAddress.IsPreferred.Equals("true")),
                    LastDateModified = cSDSupplierAddress.LastDateModified,
                    MunicipalityCode = cSDSupplierAddress.MunicipalityCode,
                    ProvinceCode = cSDSupplierAddress.ProvinceCode,
                    SuburbCode = cSDSupplierAddress.SuburbCode,
                    SupplierAddressId = cSDSupplierAddress.SupplierAddressID,
                    UniqueRegistrationReferenceNumber = cSDSupplierAddress.UniqueRegistrationReferenceNumber,
                };

                addresses.Add(supplierAddress);
            }

            return addresses;
        }

        private List<KeyValuePair<string, Guid>> GetExistingAddresses()
        {
            Trace.WriteLine("Fetching existing addresses");

            
            var addressesFromDb = crmDatabase.nvsp_GetExistingAddresses().ToList();

            return addressesFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_supplieraddressId, e.nvi_adressesId)).ToList();

            
        }

        private List<KeyValuePair<string, Guid>> GetExistingSupplierWithUniqueReferenceNumbers()
        {
            Trace.WriteLine("Fetching existing Suppliers");

            var suppliers = new EntityCollection();

            

            var suppliersFromDb = crmDatabase.nvsp_GetExistingSuppliers().ToList();

            return suppliersFromDb.Select(e => new KeyValuePair<string, Guid>(e.nvi_uniqueregistrationreferencenumber, e.accountid)).ToList();
        }

        public nvi_adresses SetSupplierAddressInfo(Objects.SupplierAddress SupplierAddress, int index, int total)
        {
            if (index % 10000 == 0)
            {
                Trace.WriteLine($"{index}/{total} mapped. {insertFailures.Count} failed");
            }
            nvi_adresses supplieraddress = new nvi_adresses();
            try
            {
                //Link address to Supplier 
                if (!string.IsNullOrEmpty(SupplierAddress.UniqueRegistrationReferenceNumber))
                {
                    supplieraddress.nvi_addressId = GetSupplierReferenceFromUniqueRegistrationNumber(SupplierAddress.UniqueRegistrationReferenceNumber);
                }
                supplieraddress.nvi_AddressLine1 = SupplierAddress.AddressLine1;
                supplieraddress.nvi_AddressLine2 = SupplierAddress.AddressLine2;

                bool typeCodeIsNumber = false;
                try
                {
                    var typeCodeNumber = Convert.ToInt32(SupplierAddress.AddressTypeCodeo);
                    typeCodeIsNumber = true;
                }
                catch (Exception e)
                {
                    typeCodeIsNumber = false;
                }
                if (typeCodeIsNumber)
                {
                    supplieraddress.nvi_addresstypecodeo = !string.IsNullOrEmpty(SupplierAddress.AddressTypeCodeo) ? new OptionSetValue(Convert.ToInt32(SupplierAddress.AddressTypeCodeo)) : null; 
                }
                supplieraddress.nvi_editdate = SupplierAddress.EditDate;
                supplieraddress.nvi_isactive = SupplierAddress.IsActive;
                supplieraddress.nvi_isdeliveryaddress = SupplierAddress.IsDeliveryAddress;
                supplieraddress.nvi_ispaymentaddress = SupplierAddress.IsPaymentAddress;
                supplieraddress.nvi_isphysicaladdress = SupplierAddress.IsPhysicalAddress;
                supplieraddress.nvi_ispostaladdress = SupplierAddress.IsPostalAddress;
                supplieraddress.nvi_IsPreferred = SupplierAddress.IsPreferred;
                supplieraddress.nvi_lastdatemodified = SupplierAddress.LastDateModified;

                supplieraddress.nvi_supplieraddressId = SupplierAddress.SupplierAddressId != 0 ? SupplierAddress.SupplierAddressId.ToString() : null;
                supplieraddress.nvi_uniqueregistrationreferencenumber = !string.IsNullOrEmpty(SupplierAddress.UniqueRegistrationReferenceNumber) ? SupplierAddress.UniqueRegistrationReferenceNumber : string.Empty;

                if (!string.IsNullOrEmpty(SupplierAddress.CountryCode) && countries.ContainsKey(SupplierAddress.CountryCode))
                {
                    supplieraddress.nvi_countrycodeId = countries[SupplierAddress.CountryCode];
                }
                if (!string.IsNullOrEmpty(SupplierAddress.ProvinceCode) && provinces.ContainsKey(SupplierAddress.ProvinceCode))
                {
                    supplieraddress.nvi_provincecodeId = provinces[SupplierAddress.ProvinceCode];
                }
                if (!string.IsNullOrEmpty(SupplierAddress.DistrictCode) && districts.ContainsKey(SupplierAddress.DistrictCode))
                {
                    supplieraddress.nvi_districtcodeId = districts[SupplierAddress.DistrictCode];
                }
                if (!string.IsNullOrEmpty(SupplierAddress.MunicipalityCode) && municipalities.ContainsKey(SupplierAddress.MunicipalityCode))
                {
                    supplieraddress.nvi_municipalitycodeId = municipalities[SupplierAddress.MunicipalityCode];
                }
                if (!string.IsNullOrEmpty(SupplierAddress.SuburbCode) && suburbs.ContainsKey(SupplierAddress.SuburbCode))
                {
                    supplieraddress.nvi_suburbcodeId = suburbs[SupplierAddress.SuburbCode];
                }
                if (!string.IsNullOrEmpty(SupplierAddress.CityCode) && cities.ContainsKey(SupplierAddress.CityCode))
                {
                    supplieraddress.nvi_citycodeId = cities[SupplierAddress.CityCode];
                }
                if (!string.IsNullOrEmpty(SupplierAddress.WardCode) && wards.ContainsKey(SupplierAddress.WardCode))
                {
                    supplieraddress.nvi_wardcodeId = wards[SupplierAddress.WardCode];
                }
            }
            catch (Exception e)
            {
                mappingFailures.Add($"{e.Message} - {e.StackTrace}");
                return supplieraddress;
            }

            return supplieraddress;
            
        }

        public EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber)
        {
            EntityReference entityresults = new EntityReference();
            QueryExpression query = new QueryExpression("account");
            query.ColumnSet = new ColumnSet("nvi_uniqueregistrationreferencenumber");
            query.Criteria.AddCondition("nvi_uniqueregistrationreferencenumber", ConditionOperator.Equal, uniqueRegistrationReferenceNumber);

            EntityCollection results = service.RetrieveMultiple(query);

            return entityresults = results != null && results.Entities.Count > 0 ? results.Entities[0].ToEntityReference() : null;
        }



        public EntityReference GetSupplierReferenceFromUniqueRegistrationNumber(string uniqueRegistrationNumber)
        {
            var matchingSuppliers = groupedSuppliers[uniqueRegistrationNumber];

            var existingSuppliers = matchingSuppliers.Select(s => new EntityReference(Account.EntityLogicalName, s)).ToList();

            var supplierRef = existingSuppliers.FirstOrDefault();

            return supplierRef;
        }

        public EntityReference GetAssiciatedAddressInfo(string code, string entityname)
        {
            QueryExpression qry = new QueryExpression(entityname);
            ColumnSet columns = new ColumnSet(true);
            if (entityname.Equals("nvi_ward"))
            {
                qry.Criteria.AddCondition(new ConditionExpression("nvi_name", ConditionOperator.Equal, code));
            }
            else
            {
                qry.Criteria.AddCondition(new ConditionExpression("nvi_code", ConditionOperator.Equal, code));

            }

            EntityCollection results = service.RetrieveMultiple(qry);

            return results != null && results.Entities.Count > 0 ? results.Entities[0].ToEntityReference() : new EntityReference();
        }

        public List<nvi_adresses> CheckIfSupplierAddressExistInCRM(string SupplierAddressId)
        {
            

            var matchingAddresses = groupedAddresses[SupplierAddressId];

            var existingAddresses = matchingAddresses.Select(a => new nvi_adresses() { Id = a, nvi_adressesId = a }).ToList();

            return existingAddresses;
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
        public void UpdateCommoditySegment(SqlConnection sqlConn, Guid CRMCommodityGroupID, int SegmentCode)
        {
            SqlCommand sqlCmd = new SqlCommand("uspSaveMDCommoditySegment", sqlConn);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.Add("@CRMCommodityGroupID", SqlDbType.UniqueIdentifier).Value = CRMCommodityGroupID;
            sqlCmd.Parameters.Add("@SegmentCode", SqlDbType.Int).Value = SegmentCode;
            sqlCmd.ExecuteNonQuery();
        }

        public Guid CreateNew(SqlConnection sqlConn, Objects.SupplierAddress supplierAddress, nvi_adresses supplieraddress)
        {
            Guid addressId = new Guid();
            try
            {
                addressId = service.Create(supplieraddress);
            }
            catch (Exception ex)
            {
                InsertErrorRow(sqlConn,"nvi_adresses", supplierAddress.UniqueRegistrationReferenceNumber, Guid.Empty, "insert", ex.Message + "CSD Record : " + supplierAddress.SupplierAddressId);
            }

            return addressId;
        }

        public void UpdateExisting(List<nvi_adresses> existingAddresses, nvi_adresses addr)
        {
            foreach (var address in existingAddresses)
            {
                var existingId = address.Id;

                nvi_adresses updateAddress = addr;
                updateAddress.Id = existingId;
                updateAddress.nvi_adressesId = existingId;

                var updateReq = new UpdateRequest
                {
                    Target = updateAddress
                };

                updateRequests.Add(updateReq);
            }
        }
    }
}
