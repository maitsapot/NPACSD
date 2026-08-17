using System;
using Microsoft.Xrm.Sdk;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using NPA.Bindings;
using NPA.CSD.Objects;

namespace NPA.CSD.Interfaces
{
    public interface IAccountRepository
    {
        
        List<Bindings.Account> CheckIfSupplierIdentificationExists(string SupplierNumber);
        Bindings.Account SetupSupplierIdentificationEntity(SupplierAccount CSDAccountInfo, int index);
        EntityReference GetRecordTypeCodeOnCRMByCSDTypeCode(string code, string entityname);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void CreateNew(Bindings.Account supplerAccountGroup);
        void UpdateExisting(List<Bindings.Account> supplierAccounts, Bindings.Account supplierAccount);
        EntityReference GetIdTypeReference(string idTypeCodeId);
        EntityReference GetGovernmentTypeReference(string governmentTypeCodeId);
        EntityReference GetCountryOfOriginReference(string countryOfOriginCodeId);
        EntityReference GetBusinessStatusCodeReference(string businessStatusCodeId);
    }
}
