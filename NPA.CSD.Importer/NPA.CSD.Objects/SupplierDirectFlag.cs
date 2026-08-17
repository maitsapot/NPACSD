using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Objects
{
    public class SupplierDirectFlag
    {
        public string DirectorId { get; set; }
        public string DirectorsSupplierFlagDescription { get; set; }
        public DateTime? DirectorSupplierFlagLastVerificationDate { get; set; }
        public string DirectorSupplierFlagType { get; set; }
        public bool? DirectorSupplierFlagValue { get; set; }
        public string Name { get; set; }
        public int DirectorFlagId { get; set; }
        public DateTime? LastDateModified { get; set; }
    }
}
