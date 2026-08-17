using System.Collections.Generic;
using System.Threading.Tasks;

namespace NPA.CSD.Repositories
{
    public interface IRepoStatistics
    {
        List<KeyValuePair<string,int>> cachedEntities {get;set;}
        List<ErrorResult> insertFailures { get; set; }
        int insertSuccessCount { get; set; }
        List<ErrorResult> mappingFailures { get; set; }
        int mappingSuccessCount { get; set; }
        string RecordType { get; set; }
        List<ErrorResult> updateFailures { get; set; }
        int updateSuccessCount { get; set; }
        int excludedByDate {get;set;}
        int totalInserts {get;set;}
        int totalUpdates {get;set;}
        int totalRecords {get;set;}
        int insertBatchesCompleted {get;set;}
        int updateBatchesCompleted {get;set;}
        List<KeyValuePair<System.Threading.Tasks.TaskStatus,int>> threadStats {get;set;}

        Task threadCount(List<Task<CrmBatch>> threads);

        void End();
        void AddCacheStat(string entity, int count);
    }
}