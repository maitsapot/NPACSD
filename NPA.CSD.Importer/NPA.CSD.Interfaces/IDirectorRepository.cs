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
    public interface IDirectorRepository
    {
        
        new_director SetDirectorInformation(Objects.SupplierDirector CSDDirector, int index, int total);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        EntityReference GetLinkedRecordOnCRM(string code, string entityname);
        int? GetEthnicgroupValue(SupplierDirector CSDDirector);
        List<new_director> CheckIfDirectorExistInCrm(string DirectorID);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void updateMDDirectorDetails(SqlConnection sqlConn, Guid CRMDirectorId, string DirectorID);
        void CreateNew(new_director director);
        void UpdateExistingDirectors(new_director director, List<new_director> directorExist);
    }
}
