using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Interfaces
{
    public interface IOverallStatsSetter
    {
        Task SetSupplierAddressStats(string supplierNumber, int? crmCount, int? sitaCount);
        Task SetSupplierGroupStats(string supplierNumber, int? crmCount, int? sitaCount);
        Task SetSupplierGroupItemStats(string supplierNumber, int? crmCount, int? sitaCount);
        Task SetSupplierOwnershipStats(string supplierNumber, int? crmCount, int? sitaCount);
        Task SetSupplierDirectorStats(string supplierNumber, int? crmCount, int? sitaCount);
        Task SetSupplierContactStats(string supplierNumber, int? crmCount, int? sitaCount);
    }
}
