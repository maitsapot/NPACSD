using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierCommodityGroupItem
    {
        public string CommodityCode { get; set; }
        public string CommodityGroupItemId { get; set; }
        public string CommodityId { get; set; }
        public DateTime? ItemCreatedDate { get; set; }
        public DateTime? ItemEditDate { get; set; }
        public DateTime? ItemLastDateModified { get; set; }
        public string SupplierCommodityGroupItemId { get; set; }

        public string CommodityGroupId { get; set; }
        public string CommodityCodeIdPair { get; set; }

    }
}
