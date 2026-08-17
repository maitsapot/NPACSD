using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Interfaces
{
    public interface IDuplicateRepository
    {
        Task RemoveGroupItemDuplicates();
    }
}
