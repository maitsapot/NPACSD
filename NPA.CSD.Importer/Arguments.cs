using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Importer
{
    public class Arguments
    {
        public const string Commodity = "commodity";
        public const string Class = "class";
        public const string Family = "family";
        public const string Segment = "segment";
         
        public const string Supplier = "supplier";
         
        public const string SupplierCommodityGroup = "suppliercommoditygroup";
        public const string GroupItem = "commoditygroupitem";
        public const string GroupToGroupItemLink = "linkgrouptoitems";
         
        public const string DirectorFlag = "directorflag";
        public const string Director = "director";
         
        public const string Address = "address";

        public const string Contact = "contact";
         
        public const string BankAccount = "bankaccount";
        public const string Ownership = "ownership";
         
        public const string Accreditation = "accreditation";

        public const string All = "all";

        public const string Test = "test";
        
        public const string RemoveDuplicates = "removeduplicates";

        public const string SetProcessedFlags = "processedflags";
        public const string GroupItemStats = "groupitemstats";
        public const string AllStats = "allstats";
        public const string SupplierNumberStats = "suppliernumbers";
    }
}
