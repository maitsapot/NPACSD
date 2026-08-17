using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierCommodity
    {
        public string CommodityGroupId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? EditDate { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? LastDateModified { get; set; }
        public string Name { get; set; }
        public bool? NationWide { get; set; }
        public bool? ProvinceWide { get; set; }
        public int SupplierCommodityCode { get; set; }
        public string UniqueRegistrationReferenceNumber { get; set; }

        public List<SupplierCommodityGroupItem> GroupItems { get; set; }

        public SupplierCommodity()
        {
            GroupItems = new List<SupplierCommodityGroupItem>();
        }

    }
}
