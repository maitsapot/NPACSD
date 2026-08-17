using NPA.CSD.Interfaces;
using NPA.CSD.Repositories;
using NPA.CSD.Statistics.Services;
using NPA.CSD.Utilities;
using NPA.XRM.Connector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NPA.CSD.Importer
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                SetTraceListeners();
                IImportLogger importLogger = new ImportFileLogger();
                IImportConfiguration config = new ImportConfiguration();

                Trace.WriteLine($"{DateTime.Now}", "STARTING");

                var importAction = args.FirstOrDefault();
                var crmConnection = new CrmConnection();
                Task.Run(async () => {await RunImport(args, config, importAction, crmConnection);}).Wait();

                Trace.WriteLine($"FINISHED");
                Trace.WriteLine($"{DateTime.Now}");

                Trace.Flush();
            }
            catch (Exception e)
            {
                
                Trace.WriteLine(e.Message,"MESSAGE");
                Trace.WriteLine(e.StackTrace,"STACKTRACE");
                
                Trace.Flush();
            }
        }

        private static async Task RunImport(string[] args, IImportConfiguration config, string importAction, CrmConnection crmConnection)
        {
            switch (importAction)
            {
                case Arguments.Segment:
                    {
                        //seems wasteful to recreate the connection each time but don't want it to time out
                        var service = crmConnection.GetConnection();
                        var repo = new SegmentRepository(service, config);
                        await repo.ImportSegments();
                        break;
                    }
                case Arguments.Family:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new FamilyRepository(service, config);
                        await repo.ImportFamilies();
                        break;
                    }
                case Arguments.Class:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new CommodityClassRepository(service, config);
                        await repo.ImportCommodityClasses();
                        break;
                    }
                case Arguments.Commodity:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new CommodityRepository(service, config);
                        await repo.ImportCommodities();
                        break;
                    }
                case Arguments.Supplier:
                    {
                        var service = crmConnection.GetConnection();
                        var accRepo = new AccountRepository(service, config);
                        await accRepo.ImportAccounts();
                        break;
                    }
                case Arguments.SupplierCommodityGroup:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new SupplierCommodityGroupRepository(service, config);
                        await repo.ImportSupplierCommodityGroups();
                        break;
                    }
                case Arguments.GroupItem:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new SupplierCommodityRepository(service, config);

                        int? startFrom = args.Length > 1 ? (int?)int.Parse(args[1]) : null;
                        int? endAt = args.Length > 1 ? (int?)int.Parse(args[2]) : null;

                        await repo.ImportGroupItems(startFrom, endAt);
                        break;
                    }               
                case Arguments.DirectorFlag:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new DirectorFlagRepository(service, config);
                        await repo.ImportDirectorFlags();
                        break;
                    }
                case Arguments.Director:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new DirectorRepository(service, config);
                        await repo .ImportDirectors();
                        break;
                    }
                case Arguments.Address:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new AddressRepository(service, config);
                        await repo .ImportAddresses();
                        break;
                    }
                case Arguments.Contact:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new ContactRepository(service, config);
                        await repo .ImportContacts();
                        break;
                    }
                /*contact linker goes here*/
                case Arguments.BankAccount:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new BankAccountRepository(service, config);
                        await repo.ImportBankAccounts();
                        break;
                    }
                case Arguments.Ownership:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new OwnershipRepository(service, config);
                        await repo.ImportOwnership();
                        break;
                    }
                case Arguments.Accreditation:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new AccreditationRepository(service, config);
                        await repo.ImportAccreditations();
                        break;
                    }
                case Arguments.GroupItemStats:
                    {
                        var repo = new GroupStatsService(config);
                        await repo.SetSupplierGroupItemStats(); 
                        
                        break;
                    }
                case Arguments.AllStats:
                    {
                        var repo = new StatsService(config);
                        await repo.SetSupplierStats(); 
                        
                        break;
                    }
                case Arguments.RemoveDuplicates:
                    { 
                        var repo = new DuplicateRepository(config);
                        await repo.RemoveGroupItemDuplicates();
                        break;
                    }
                case Arguments.SupplierNumberStats:
                    { 
                        var repo = new StatsService(config);
                        await repo.SetSupplierNumbers();
                        break;
                    }
                case Arguments.All:
                    {
                        var service = crmConnection.GetConnection();

                        SegmentRepository segmentRepository = new SegmentRepository(service, config);
                        await segmentRepository .ImportSegments();

                        FamilyRepository familyRepository = new FamilyRepository(service, config);
                        await familyRepository.ImportFamilies();

                        CommodityClassRepository commodityClassRepository = new CommodityClassRepository(service, config);
                        await commodityClassRepository.ImportCommodityClasses();

                        CommodityRepository commodityRepository = new CommodityRepository(service, config);
                        await commodityRepository.ImportCommodities();

                        AccountRepository accountRepository = new AccountRepository(service, config);
                        await accountRepository.ImportAccounts();

                        DirectorRepository directorRepository = new DirectorRepository(service, config);
                        await directorRepository.ImportDirectors();

                        DirectorFlagRepository directorFlagRepository = new DirectorFlagRepository(service, config);
                        await directorFlagRepository.ImportDirectorFlags();

                        AddressRepository addressRepository = new AddressRepository(service, config);
                        await addressRepository.ImportAddresses();

                        ContactRepository contactRepository = new ContactRepository(service, config);
                        await contactRepository.ImportContacts();

                        BankAccountRepository bankAccountRepository = new BankAccountRepository(service, config);
                        await bankAccountRepository.ImportBankAccounts();

                        OwnershipRepository ownershipRepository = new OwnershipRepository(service, config);
                        await ownershipRepository.ImportOwnership();

                        AccreditationRepository accreditationRepository = new AccreditationRepository(service, config);
                        await accreditationRepository.ImportAccreditations();

                        break;
                    }
                case Arguments.Test:
                    {
                        var service = crmConnection.GetConnection();
                        var repo = new BaseRepository(config);
                        break;
                    }
                default:
                    break;
            }
        }

        private static void SetTraceListeners()
        {
            try
            {
                TextWriterTraceListener listener = new TextWriterTraceListener(System.Console.Out);
                Trace.Listeners.Add(listener);

                bool logsEnabled = false;
                logsEnabled = bool.Parse(ConfigurationManager.AppSettings.Get("logsEnabled"));

                Trace.WriteLine($"Trace Enabled: {logsEnabled}");

                if (logsEnabled)
                {
                    var logPath = ConfigurationManager.AppSettings.Get("logsOutputFolder");
                    var fileName = $"{DateTime.Now.ToString("yyyyMMdd-HHss")}.txt";
                    var fullPath = $"{logPath}\\{fileName}";

                    Stream fileStream = File.Create(fullPath);

                    TextWriterTraceListener textListener = new TextWriterTraceListener(fileStream);
                    Trace.AutoFlush = true;

                    Trace.Listeners.Add(textListener);
                }
            }
            catch { }
        }
    }
}
