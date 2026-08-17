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
    public interface ISupplierCommodityGroupRepository
    {
        
        List<nvi_commoditygroups> CheckIfSupplierCommodityGroupExistInCrm(int? commodityGroupID);
        nvi_commoditygroups SetSupplierCommodityGroup(SupplierCommodity SupplierCommodityGroup);
        void MapCommodityCollectionEntitiesToCommodityGroup(List<nvi_commodity> commodities, nvi_commoditygroups suppliercommoditygroup);
        List<nvi_commodity> GetCommoditiesLinkedToCommodityGroup(int? commodityid);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        EntityReference GetAssociatedProvinceInfo(string provincecode);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        Guid CreateNew(SqlConnection sqlConn, SupplierCommodity supplierCommodity, nvi_commoditygroups suppliercommoditygroup);

    }
}
