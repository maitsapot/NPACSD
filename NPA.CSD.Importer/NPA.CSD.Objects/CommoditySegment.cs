using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class CommoditySegment
    {
        public string Name { get; set; }
        public bool? IsActive { get; set; }
        public int? CommoditySegmentID { get; set; }
        public string Code { get; set; }
        public DateTime? EffectiveDate { get; set; }
    }
}
