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
    public interface IDirectorFlagRepository
    {

        nvi_supplierdirectorflag SetSupplierDirectorFlagInformation(SupplierDirectFlag CSDDirector, int index, int total);
        OptionSetValue GetDirectorFlagType(string DirectorSupplierFlagType);
        List<nvi_supplierdirectorflag> CheckIfDirectorFlagExistInCrm(string DirectorID);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void updateMDDirectorDetails(SqlConnection sqlConn, Guid CRMDirectorId, string DirectorID);
        void CreateNew(nvi_supplierdirectorflag directorFlag);
        void UpdateExisting(nvi_supplierdirectorflag director, List<nvi_supplierdirectorflag> existingDirectorFlags);
    }
}
