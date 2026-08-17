using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierBankAccount
    {
        public string AccountHolder { get; set; }
        public string AccountNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string BankAccountCode { get; set; }
        public string BankAccountId { get; set; }
        public string BankAccountStatusCode { get; set; }
        public int? BankAccountTypeCode { get; set; }
        public string BankAccountVerificationDate { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BranchNumber { get; set; }
        public string CountryCode { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? EditDate { get; set; }
        public string FirstName { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsForeignBankAccount { get; set; }
        public string IsIdentifierLinkedAtBank { get; set; }
        public bool? IsPreferredAccount { get; set; }
        public string IsShareFundingAccount { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }
        public int SupplierBankAccountId { get; set; }
        public Guid SupplierID { get; set; }
        public string Title { get; set; }
        public string UniqueRegistrationReferenceNumber { get; set; }
        public string ZipCode { get; set; }


    }
}
