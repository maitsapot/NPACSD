using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace NPA.CSD.Repositories
{
    

    public class RepoStatistics : IRepoStatistics
    {
        
        public string RecordType { get; set; }
        public int mappingSuccessCount { get; set; }
        public List<ErrorResult> mappingFailures { get; set; }
        public int insertSuccessCount { get; set; }
        public List<ErrorResult> insertFailures { get; set; }
        public int updateSuccessCount { get; set; }
        public List<ErrorResult> updateFailures { get; set; }
        public List<KeyValuePair<string, int>> cachedEntities { get; set; }
        public int totalRecords { get; set; }
        public int excludedByDate { get; set; }
        public int totalInserts { get; set; }
        public int totalUpdates { get; set; }
        public int insertBatchesCompleted {get;set;}
        public int updateBatchesCompleted {get;set;}
        public List<KeyValuePair<TaskStatus, int>> threadStats {get;set; }

        private Stopwatch _timer;

        public RepoStatistics(string recordType)
        {
            cachedEntities = new List<KeyValuePair<string, int>>();
            mappingFailures = new List<ErrorResult>();
            insertFailures = new List<ErrorResult>();
            updateFailures = new List<ErrorResult>();
            RecordType = recordType;
            _timer = new Stopwatch();
            _timer.Start();
            totalRecords = 0;
            excludedByDate = 0;
            totalInserts = 0;
            totalUpdates = 0;
            mappingSuccessCount = 0;
            insertSuccessCount = 0;
            updateSuccessCount = 0;
            threadStats = new List<KeyValuePair<TaskStatus, int>>();
        }

        public void End()
        {
            _timer.Stop();
        }

        public void AddCacheStat(string entity, int count)
        {
            cachedEntities.Add(new KeyValuePair<string, int>(entity,count));
        }

        private PropertyInfo[] _PropertyInfos = null;

        public override string ToString()
        {
            if(_PropertyInfos == null)
                _PropertyInfos = this.GetType().GetProperties();

            var sb = new StringBuilder();

            foreach (var info in _PropertyInfos)
            {
                var value = info.GetValue(this, null) ?? "(null)";
                sb.AppendLine(info.Name + ": " + value.ToString());
            }

            sb.AppendLine($"Duration: {_timer.Elapsed}");

            return sb.ToString();
        }

        public async Task threadCount(List<Task<CrmBatch>> threads)
        {
            await Task.Run(() =>
            {
                var sb = new StringBuilder();
                var threadsNow = threads.GroupBy(t => t.Status).Select(s => new KeyValuePair<TaskStatus, int>(s.Key,s.Count())).ToList();

                threadStats = threadsNow;

                threadStats.ForEach(ts =>
                {
                    sb.AppendLine($"{ts.Key}: {ts.Value}");
                });

                Trace.WriteLine(sb.ToString());
            });
            


        }

    }
}
