using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class CommodityClass
    {
        public string CommodityName { get; set; }
        public string Code { get; set; }
        public int ClassId { get; set; }
        public int CommodityId { get; set; }
        public int CommodityFamilyId { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool? IsActive { get; set; }
        public Guid? SegmentReferenceId { get; set; }
    }
}
