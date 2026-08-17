using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NPA.CSD.Objects.Helper
{
    public class SupplierWithCount
    {
        public string SupplierNumber { get; set; }
        public int ItemCount { get; set; }
        public Guid AccountId { get; set; }
    }
}
