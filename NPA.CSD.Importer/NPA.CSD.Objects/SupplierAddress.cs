using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierAddress
    {
        public string AddressId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressTypeCodeo { get; set; }
        public string CityCode { get; set; }
        public string CountryCode { get; set; }
        public string DistrictCode { get; set; }
        public DateTime? EditDate { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeliveryAddress { get; set; }
        public bool? IsPaymentAddress { get; set; }
        public bool? IsPhysicalAddress { get; set; }
        public bool? IsPostalAddress { get; set; }
        public bool? IsPreferred { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string MunicipalityCode { get; set; }
        public string ProvinceCode { get; set; }
        public string SuburbCode { get; set; }
        public int SupplierAddressId { get; set; }
        public string UniqueRegistrationReferenceNumber { get; set; }
        public string WardCode { get; set; }

    }
}
