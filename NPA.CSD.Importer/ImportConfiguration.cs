using NPA.CSD.Interfaces;
using NPA.CSD.Repositories;
using System.Configuration;

namespace NPA.CSD.Importer
{
    public class ImportConfiguration : IImportConfiguration
    {
        public string dateConfigName {get;set;}
        public string batchSizeString {get;set;}
        public int batchSize {get;set;}
        public string insertEnabledSetting {get;set;}
        public string updateEnabledSetting {get;set;}
        public bool insertEnabled {get;set;}
        public bool updateEnabled {get;set;}

        public int semaMax {get;set;}

        public int semaInitial {get;set;}
        public int overallSemaMax {get;set;}
        public int overallSemaInitial {get;set;}
        public string flattenOption {get;set;}
        public bool flatten {get;set;}
        public int semaStatMax {get;set;}
        public int semaStatInit {get;set;}
        public bool statInsert {get;set;}
        public bool statUpdate {get;set;}
        public bool deleteEnabled {get;set;}

        public ImportConfiguration()
        {
            dateConfigName = ConfigurationManager.AppSettings.Get("importDateConfig");
            this.batchSizeString = ConfigurationManager.AppSettings["crmBatchSize"];
            this.batchSize = string.IsNullOrEmpty(this.batchSizeString) ? 100 : int.Parse(this.batchSizeString);

            this.insertEnabledSetting = ConfigurationManager.AppSettings["insertEnabled"];
            this.insertEnabled = string.IsNullOrEmpty(this.insertEnabledSetting) ? false : bool.Parse(this.insertEnabledSetting);

            this.updateEnabledSetting = ConfigurationManager.AppSettings["updateEnabled"];
            this.updateEnabled = string.IsNullOrEmpty(this.updateEnabledSetting) ? false : bool.Parse(this.updateEnabledSetting);

            this.flattenOption = ConfigurationManager.AppSettings["flattenOption"];
                this.flatten = bool.Parse(string.IsNullOrEmpty(this.flattenOption) ? false.ToString() : this.flattenOption);



            semaInitial = int.Parse(ConfigurationManager.AppSettings["semaInitial"]);
            semaMax = int.Parse(ConfigurationManager.AppSettings["semaMax"]);

            overallSemaInitial = int.Parse(ConfigurationManager.AppSettings["overallSemaInitial"]);
            overallSemaMax = int.Parse(ConfigurationManager.AppSettings["overallSemaMax"]);

            semaStatInit = int.Parse(ConfigurationManager.AppSettings["semaStatInit"]);
            semaStatMax = int.Parse(ConfigurationManager.AppSettings["semaStatMax"]);

            statInsert = bool.Parse(ConfigurationManager.AppSettings["statInsert"]);
            statUpdate = bool.Parse(ConfigurationManager.AppSettings["statUpdate"]);

            deleteEnabled = true;
        }
    }
}