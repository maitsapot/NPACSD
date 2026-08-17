using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierContact
    {
        public string ContactId { get; set; }
        public string ContactIdName { get; set; }
        public bool? DoNotEmail { get; set; }
        public bool? DoNotFax { get; set; }
        public bool? DoNotPhone { get; set; }
        public string EmailAddress1 { get; set; }
        public string Fax { get; set; }
        public string FirstName { get; set; }
        public int? ForeignIdNumber { get; set; }
        public string ForeignPassportNumber { get; set; }
        public string IdentificationNumber { get; set; }
        public int? IdentificationTypeId { get; set; }
        public bool? IsPreferred { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string LastName { get; set; }
        public string MobilePhone { get; set; }
        public Guid ParentCustomerId { get; set; }
        public string SAIdNumber { get; set; }
        public int? SupplierContactId { get; set; }
        public string Telephone1 { get; set; }
        public string UniqueRegistrationReferenceNumber { get; set; }
        public string WebsiteUrl { get; set; }
        public string WorkPermitNumber { get; set; }
        public string ForeignIdNo { get; set; }
    }
}
