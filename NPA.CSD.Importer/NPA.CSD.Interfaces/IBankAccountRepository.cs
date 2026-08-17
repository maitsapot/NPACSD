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
    public interface IBankAccountRepository
    {
        
        List<nvi_bankaccount> CheckIfSupplierBankAccountExistInCRM(string bankaccountId);
        nvi_bankaccount SetSupplierBankAccountInfo(SupplierBankAccount cSDSupplierBankAccount, int index, int tota);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void CreateNew(nvi_bankaccount supplierbankaccount);
        void UpdateExistingSupplierBankAccounts(nvi_bankaccount supplierbankaccount, List<nvi_bankaccount> supplierbankaccountExist);
    }
}
