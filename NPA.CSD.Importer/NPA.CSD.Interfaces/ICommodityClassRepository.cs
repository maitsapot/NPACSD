using Microsoft.Xrm.Sdk;
using NPA.Bindings;
using NPA.CSD.Objects;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Interfaces
{
    public interface ICommodityClassRepository
    {
        nvi_class SetCommodityClass(CommodityClass Commodity, int index, int total);
        List<nvi_class> CheckIfCommodityClassExists(string CommodityId);
        void CreateNew(nvi_class commodity);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        EntityReference GetFamilyReferenceById(int familyId);
    }
}
