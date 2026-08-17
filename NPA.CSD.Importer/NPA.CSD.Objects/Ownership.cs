using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class Ownership
    {
        public DateTime? CreatedDate { get; set; }
        public DateTime? EditDate { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string LegalName { get; set; }
        public string Name { get; set; }
        public int? OwnershipNonNaturalId { get; set; }
        public decimal? ShareInterestPercentage { get; set; }
        public Guid? SupplierId { get; set; }
        public string SupplierNumber { get; set; }
        public string TradingName { get; set; }
        public string UniqueRegistrationReferenceNumber { get; set; }
        public string SupplierOwnershipNonNaturalID { get; set; }

    }
}
