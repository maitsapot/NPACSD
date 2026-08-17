using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Interfaces
{
    public interface IGroupItemCounter
    {
        Task<int?> GetGroupItemCrmCount(string supplierNumber);
        Task<int?> GetGroupItemCsdCount(string supplierNumber);
    }

    public interface IAddressCounter
    {
        Task<int?> GetAddressCrmCount(string supplierNumber);
        Task<int?> GetAddressCsdCount(string supplierNumber);
    }

    public interface IContactCounter
    {
        Task<int?> GetContactCrmCount(string supplierNumber);
        Task<int?> GetContactCsdCount(string supplierNumber);
    }
    public interface IOwnershipCounter
    {
        Task<int?> GetOwnershipCrmCount(string supplierNumber);
        Task<int?> GetOwnershipCsdCount(string supplierNumber);
    }
    public interface IDirectorCounter
    {
        Task<int?> GetDirectorCrmCount(string supplierNumber);
        Task<int?> GetDirectorCsdCount(string supplierNumber);
    }
    public interface IGroupCounter
    {
        Task<int?> GetGroupCrmCount(string supplierNumber);
        Task<int?> GetGroupCsdCount(string supplierNumber);
    }
}
