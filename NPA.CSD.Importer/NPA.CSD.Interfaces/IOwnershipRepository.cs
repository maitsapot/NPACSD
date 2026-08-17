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
    public interface IOwnershipRepository
    {
        
        List<nvi_ownershipnonnaturals> CheckIfSupplierOwnershipNonNaturalsExistInCRM(string supplierOwnershipnonnaturalId);
        nvi_ownershipnonnaturals SetSupplierOwnershipNonNaturals(Ownership cSDSupplierOwnershipNonNaturals, int index, int total);
        EntityReference GetSupplierEntityOnCRM(string uniqueRegistrationReferenceNumber);
        void InsertErrorRow(SqlConnection sqlConn, string tblName, string supplierNumber, Guid identifier, string transactionType, string errorMessage);
        void CreateNew(nvi_ownershipnonnaturals owner);
        void UpdateExisting(nvi_ownershipnonnaturals owner, List<nvi_ownershipnonnaturals> existingOwners);
    }
}
