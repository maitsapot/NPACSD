using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPA.CSD.Objects;
using System.Data.SqlClient;
using NPA.Bindings;

namespace NPA.CSD.Interfaces
{
    public interface ISegmentRepository
    {
        nvi_segment SetCommoditySegment(CommoditySegment csdData, int index, int total);
        List<nvi_segment> CheckIfCommoditySegmentExist(string RowName);
        void CreateNew(nvi_segment segment);
        void UpdateExisting(nvi_segment segment, List<nvi_segment> segments);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
    }
}
