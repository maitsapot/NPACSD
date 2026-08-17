using Microsoft.Xrm.Sdk;
using NPA.Bindings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NPA.CSD.Objects
{
    public class CommodityDataObject
    {
        public EntityReference SegmentReference { get; set; }
        public EntityReference FamilyReference { get; set; }
        public EntityReference ClassReference { get; set; }
        public EntityReference CommodityReference { get; set; }

        public CommodityDataObject()
        {

        }

        public CommodityDataObject(Guid SegmentId, Guid FamilyId, Guid ClassId, Guid CommodityId)
        {
            SegmentReference = new EntityReference(nvi_segment.EntityLogicalName, SegmentId);
            FamilyReference = new EntityReference(nvi_family.EntityLogicalName, FamilyId);
            ClassReference = new EntityReference(nvi_class.EntityLogicalName, ClassId);
            CommodityReference = new EntityReference(nvi_commodity.EntityLogicalName, CommodityId);
        }

    }
}
