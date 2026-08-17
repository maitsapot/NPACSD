using NPA.CSD.Interfaces;
using NPA.CSD.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Statistics.Upsert
{
    public class OverallStatsSetter : IOverallStatsSetter
    {
        private IImportConfiguration config;
        public OverallStatsSetter(IImportConfiguration config)
        {
            this.config = config;
        }

        public async Task SetSupplierAddressStats(string supplierNumber, int? crmCount, int? sitaCount)
        {
            await Task.Run(() =>
            {
                using (var ctx = new CSDCRMDataWarehouseEntities())
                {
                    var stat = ctx.SupplierAddressStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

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
                        
                        stat = new SupplierAddressStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            ctx.SupplierAddressStats.Add(stat);
                            ctx.SaveChanges();
                        }
                    }
                }
            });
        }

        public async Task SetSupplierContactStats(string supplierNumber, int? crmCount, int? sitaCount)
        {
            await Task.Run(() =>
            {
                using (var ctx = new CSDCRMDataWarehouseEntities())
                {
                    var stat = ctx.SupplierContactsStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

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
                        stat = new SupplierContactsStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            ctx.SupplierContactsStats.Add(stat);
                            ctx.SaveChanges();
                        }
                    }
                }
            });
        }

        public async Task SetSupplierDirectorStats(string supplierNumber, int? crmCount, int? sitaCount)
        {
            await Task.Run(() =>
            {
                using (var ctx = new CSDCRMDataWarehouseEntities())
                {
                    var stat = ctx.SupplierDirectorStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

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
                        
                        stat = new SupplierDirectorStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            ctx.SupplierDirectorStats.Add(stat);
                            ctx.SaveChanges();
                        }
                    }
                }
            });
        }

        public async Task SetSupplierGroupItemStats(string supplierNumber, int? crmCount, int? sitaCount)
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

        public async Task SetSupplierGroupStats(string supplierNumber, int? crmCount, int? sitaCount)
        {
            await Task.Run(() =>
            {
                using (var ctx = new CSDCRMDataWarehouseEntities())
                {
                    var stat = ctx.SupplierCommodityGroupStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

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
                        
                        stat = new SupplierCommodityGroupStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            ctx.SupplierCommodityGroupStats.Add(stat);
                            ctx.SaveChanges();
                        }
                    }
                }
            });
        }

        public async Task SetSupplierOwnershipStats(string supplierNumber, int? crmCount, int? sitaCount)
        {
            await Task.Run(() =>
            {
                using (var ctx = new CSDCRMDataWarehouseEntities())
                {
                    var stat = ctx.SupplierOwnershipStats.FirstOrDefault(c => c.SupplierNumber == supplierNumber);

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
                        stat = new SupplierOwnershipStat
                        {
                            CrmCount = crmCount,
                            SitaCount = sitaCount,
                            SupplierNumber = supplierNumber,
                            ChangeDate = DateTime.Now,
                        };

                        if (config.statInsert)
                        {
                            ctx.SupplierOwnershipStats.Add(stat);
                            ctx.SaveChanges();
                        }
                    }
                }
            });
        }
    }
}
