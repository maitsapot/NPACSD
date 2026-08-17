using Microsoft.Xrm.Sdk.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Repositories
{
    public class CrmBatch
    {
        public ExecuteMultipleRequest Request { get; set; }
        public ExecuteMultipleResponse Response { get; set; }
    }
}
