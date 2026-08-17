namespace NPA.CSD.Interfaces
{
    public interface IImportConfiguration
    {
        string dateConfigName { get; set; }
        string batchSizeString { get; set; }
        int batchSize { get; set; }
        string insertEnabledSetting { get; set; }
        string updateEnabledSetting { get; set; }
        bool insertEnabled { get; set; }
        bool updateEnabled { get; set; }
        int semaMax { get; }
        int semaInitial { get; }
        int overallSemaMax { get; set; }
        int overallSemaInitial { get; set; }
        string flattenOption { get; set; }
        bool flatten { get; set; }
        int semaStatMax { get; set; }
        int semaStatInit { get; set; }
        bool statInsert { get; set; }
        bool statUpdate { get; set; }
        bool deleteEnabled { get; set; }
    }
}