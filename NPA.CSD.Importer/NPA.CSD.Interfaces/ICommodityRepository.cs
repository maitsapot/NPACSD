using Microsoft.Xrm.Sdk;
using NPA.Bindings;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using NPA.CSD.Objects;

namespace NPA.CSD.Interfaces
{
    public interface ICommodityRepository
    {
        nvi_commodity SetCommodity(Objects.Commodity Commodity, int index, int total);
        List<nvi_commodity> CheckIfCommodityExists(string CommodityId);
        EntityReference GetCommodityClassReferenceById(string CommodityClassId);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
    }
}
