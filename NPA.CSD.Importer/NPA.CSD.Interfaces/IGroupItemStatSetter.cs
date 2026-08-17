using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Interfaces
{
    public interface IGroupItemStatSetter
    {
        Task UpdateSupplierGroupItemStats(string supplierNumber, int? crmCount, int? sitaCount);
    }
}
