using Microsoft.Xrm.Sdk;
using NPA.Bindings;
using NPA.CSD.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Interfaces
{
    public interface IFamilyRepository
    {
        nvi_family SetCommodityFamily(CommodityFamily Family, int index, int total);
        List<nvi_family> CheckIfCommodityFamilyExists(string FamilyCode);
        EntityReference GetSegmentReferenceById(int segmentID);
    }
}
