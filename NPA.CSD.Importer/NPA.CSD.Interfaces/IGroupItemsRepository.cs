using System;
using Microsoft.Xrm.Sdk;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPA.CSD.Objects;
using System.Data.SqlClient;
using NPA.Bindings;

namespace NPA.CSD.Interfaces
{
    public interface IGroupItemsRepository
    {
        
        List<nvi_commoditygroupitem> CheckIfSupplierCommodityGroupItemExistInCrm(string commodityGroupItemID);
        nvi_commoditygroupitem SetSupplierCommodityGroupItem(SupplierCommodityGroupItem SupplierCommodityGroupItem, int index, int total);
        EntityReference GetCommodityUsingCommodityCode(string commodityCode);
        EntityReference GetCommodityGroupUsingCommodityGroupId(string commodityGroupId);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        EntityReference GetAssociatedProvinceInfo(string provincecode);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void MapCommodityCollectionEntitiesToCommodityGroup(List<nvi_commodity> commodities, nvi_commoditygroupitem suppliercommoditygroup);
        void CreateNewGroupItem(nvi_commoditygroupitem commodityGroupItem);
        void UpdateExistingSupplierGroupItems(nvi_commoditygroupitem supplierCommodityGroupItem, List<nvi_commoditygroupitem> supplierGroupItemExists);
    }
}
