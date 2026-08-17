using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class CommodityFamily
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string FamilyId { get; set; }
        public int? SegmentId { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool? IsActive { get; set; }
        public Guid? SegmentReferenceId { get; set; }
    }
}
