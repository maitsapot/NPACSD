using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierAccreditation
    {
        public string AccreditationID { get; set; }
        public string AccreditationNumber { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Description { get; set; }
        public DateTime? EditDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string LastVerificationDate { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string StatusCode { get; set; }
        public int SupplierAccreditationID { get; set; }
        public string UniqueRegistrationReferenceNumber { get; set; }

    }
}
