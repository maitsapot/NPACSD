using System;
using Microsoft.Xrm.Sdk;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPA.CSD.Objects;
using System.Data.SqlClient;

namespace NPA.CSD.Interfaces
{
    public interface IContactRepository
    {
        Bindings.Contact SetsuppliercontactInformation(SupplierContact CSDSupplierContact, int index, int total);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        EntityReference GetIdTypeCode(int? identificationTypeCode);
        List<Bindings.Contact> CheckIfSupplierContactExistFromCRM(string ContactId);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void updateMDDirectorDetails(SqlConnection sqlConn, Guid CRMDirectorId, string DirectorID);
        void UpdateExistingSupplierContacts(Bindings.Contact suppliercontact, List<Bindings.Contact> contactExist);
        void CreateNew(Bindings.Contact suppliercontact);
    }
}
