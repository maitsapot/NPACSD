using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Repositories
{
    public class GroupItemStatSetter : IGroupItemStatSetter
    {
        private IImportConfiguration config;

        public GroupItemStatSetter(IImportConfiguration config)
        {
            this.config = config;
        }

        public async Task UpdateSupplierGroupItemStats(string supplierNumber, int? crmCount, int? sitaCount)
        {
            await Task.Run(() =>
            {
                using (var csdAdapterDb = new CSDCRMAdapterEntities())
                {
                    CsdStat stat = csdAdapterDb.CsdStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

                    if (stat == null)
                    {

                        stat = new CsdStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            csdAdapterDb.CsdStats.Add(stat);
                            csdAdapterDb.SaveChanges();
                        }
                    }
                    else
                    {
                        if (config.statUpdate)
                        {
                            stat.CrmCount = crmCount;
                            stat.SitaCount = sitaCount;
                            stat.SupplierNumber = supplierNumber;
                            stat.ChangeDate = DateTime.Now;
                            csdAdapterDb.SaveChanges(); 
                        }
                    }

                    
                }
            });
        }
    }
}
