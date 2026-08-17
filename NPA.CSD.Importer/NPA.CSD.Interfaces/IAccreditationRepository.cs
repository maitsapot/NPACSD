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
    public interface IAccreditationRepository
    {
        
        List<nvi_accreditation> CheckIfSupplierAccreditationsExistInCRM(string accreditationID);
        nvi_accreditation SetSupplierAccreditationInfo(SupplierAccreditation cSDSupplierAccreditation, int index, int total);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        EntityReference GetSupplierAccreditationBodyByCode(string accreditationid);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void CreateAccreditation(string AccreditationID, Guid accreditationId, nvi_accreditation supplierAccreditation);
        void UpdateExistingSupplierAccreditations(List<nvi_accreditation> existingSupplierAccreditations, nvi_accreditation supplierAccreditation);
    }
}
