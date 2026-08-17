using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using NPA.Bindings;
using NPA.CSD.Objects;

namespace NPA.CSD.Interfaces
{
    public interface IAddressRepository
    {

        nvi_adresses SetSupplierAddressInfo(SupplierAddress SupplierAddress, int index, int total);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        EntityReference GetAssiciatedAddressInfo(string code, string entityname);
        List<nvi_adresses> CheckIfSupplierAddressExistInCRM(string SupplierAddressId);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void UpdateCommoditySegment(SqlConnection sqlConn, Guid CRMCommodityGroupID, int SegmentCode);
        void CreateNew(nvi_adresses supplieraddress);
        void UpdateExisting(List<nvi_adresses> existingAddresses, nvi_adresses addr);
    }
}
