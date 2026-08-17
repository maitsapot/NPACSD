using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Upsert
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
                using (var ctx = new CSDCRMDataWarehouseEntities())
                {
                    var stat = ctx.SupplierGroupItemStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

                    if (stat != null)
                    {
                        if (config.statUpdate)
                        {
                            stat.CrmCount = crmCount;
                            stat.SitaCount = sitaCount;
                            stat.SupplierNumber = supplierNumber;
                            stat.ChangeDate = DateTime.Now;
                            ctx.SaveChanges(); 
                        }
                        
                    }
                    else
                    {
                        stat = new SupplierGroupItemStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            ctx.SupplierGroupItemStats.Add(stat);
                            ctx.SaveChanges();
                        }
                    }
                }
            });
        }
    }
}
