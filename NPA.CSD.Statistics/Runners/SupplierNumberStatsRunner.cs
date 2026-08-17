using NPA.CSD.Connector;
using NPA.CSD.Interfaces;
using NPA.CSD.Statistics.Lookups;
using NPA.CSD.Statistics.Retrieval;
using NPA.CSD.Statistics.Upsert;
using NPA.XRM.EF;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace NPA.CSD.Statistics.Runners
{
    public class SupplierNumberStatsRunner
    {
        private IImportConfiguration config;
        private int csdCount;
        private int crmCount;

        public SupplierNumberStatsRunner(IImportConfiguration config)
        {
            Trace.WriteLine($"Stat Runner Starting");
            this.config = config;
            csdCount = 0;
            crmCount = 0;
            Trace.WriteLine($"Stat Runner Ready");
        }
        public async Task ExecuteBatch()
        {

            try
            {
                
                var statsSetter = new OverallStatsSetter(this.config);
                IEnumerable<string> inCrmNotInCsd = new List<string>();
                IEnumerable<string> inCsdNotInCrm = new List<string>();
                IEnumerable<string> inCsd = new List<string>();
                IEnumerable<string> inCrm = new List<string>();


                await Task.Run(() =>
                {
                    using (var statsDb = new CSDCRMDataWarehouseEntities())
                    {
                        statsDb.nvsp_ClearCrmSupplierNumbers();
                        statsDb.nvsp_ClearCsdSupplierNumbers();
                    }
                });

                await Task.Run(() =>
                {

                    using (var csdDb = new CSDCRMAdapterEntities())
                    {
                        inCsd = csdDb.GetSupplierNumbers().ToList();
                        csdCount = inCsd.Count();
                        Trace.WriteLine($"{csdCount} CSD Items");
                    }
                    
                    
                });

                await Task.Run(() =>
                {
                    using (var crmDb = new CRMPROC_MSCRMEntities())
                    {
                        inCrm = crmDb.usgGetSupplierNumbers().ToList();
                        crmCount = inCrm.Count();
                        Trace.WriteLine($"{crmCount} CRM Items");
                    }
                });

                await Task.Run(() =>
                {
                    inCrmNotInCsd = inCrm.Except(inCsd);
                    inCsdNotInCrm = inCsd.Except(inCrm);

                    using (var statsDb = new CSDCRMDataWarehouseEntities())
                    {
                        foreach (var crmItem in inCrmNotInCsd)
                        {
                            var crm = new crmSupplierNumber
                            {
                                SupplierNumber = crmItem
                            };

                            statsDb.crmSupplierNumbers.Add(crm);

                        }

                        foreach (var csdItem in inCsdNotInCrm)
                        {
                            var csd = new csdSupplierNumber
                            {
                                SupplierNumber = csdItem
                            };

                            statsDb.csdSupplierNumbers.Add(csd);
                        }

                        statsDb.SaveChanges();
                    }
                });

                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private CSDCRMDataWarehouseEntities AddToCsdContext(CSDCRMDataWarehouseEntities context,
            csdSupplierNumber entity, int count, int commitCount, bool recreateContext)
        {
            context.Set<csdSupplierNumber>().Add(entity);

            if (count % commitCount == 0)
            {
                context.SaveChanges();
                if (recreateContext)
                {
                    context.Dispose();
                    context = new CSDCRMDataWarehouseEntities();
                    context.Configuration.AutoDetectChangesEnabled = false;
                }
            }

            return context;
        }
 

        private CSDCRMDataWarehouseEntities AddToCrmContext(CSDCRMDataWarehouseEntities context,
            crmSupplierNumber entity, int count, int commitCount, bool recreateContext)
        {
            context.Set<crmSupplierNumber>().Add(entity);

            if (count % commitCount == 0)
            {
                context.SaveChanges();
                if (recreateContext)
                {
                    context.Dispose();
                    context = new CSDCRMDataWarehouseEntities();
                    context.Configuration.AutoDetectChangesEnabled = false;
                }
            }

            return context;
        }

    }
}

