using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NPA.CSD.Objects
{
    public class Commodity
    {
        public int? ClassId { get; set; }
        public string Code { get; set; }
        public int? CommodityId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool? IsActive { get; set; }
        public string Name { get; set; }

    }
}
