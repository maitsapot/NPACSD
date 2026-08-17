using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NPA.CSD.Utilities
{
    public class ImportFileLogger : IImportLogger
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; private set; }
        public IEnumerable<ImportLogItem> LogItems { get { return _logItems.AsEnumerable(); } }
        public IEnumerable<ImportLogCounter> Counters { get { return _counters.AsEnumerable(); } }

        private readonly List<ImportLogCounter> _counters;
        private readonly List<ImportLogItem> _logItems;

        public ImportFileLogger()
        {
            StartTime = DateTime.Now;
            _logItems = new List<ImportLogItem>();
            _counters = new List<ImportLogCounter>();

            if (!Directory.Exists("Logs"))
            {
                Directory.CreateDirectory("Logs");
            }

            if (!File.Exists($"Logs\\{StartTime.ToString("yyyy-MM-dd")}.txt"))
            {
                File.AppendAllText($"Logs\\{StartTime.ToString("yyyy-MM-dd")}.txt", $"{"Time".PadRight(32)}{"Level".PadRight(16)}{"Category".PadRight(32)}{"RecordId".PadRight(32)}Message\r\n");
            }

            LogInfo("General", "Session Started");
        }

        public void EndSession()
        {
            EndTime = DateTime.Now;
        }

        public void LogInfo(string category, string message, string recordId = "Not Set")
        {
            AddLogItem(category, message, recordId, ImportLogItemLevel.Information);
        }

        public void LogError(string category, string message, string recordId = "Not Set")
        {
            AddLogItem(category, message, recordId, ImportLogItemLevel.Error);
        }

        public void LogError(string category, Exception ex, string recordId = "Not Set")
        {
            AddLogItem(category, ex.ToString(), recordId, ImportLogItemLevel.Error);
        }

        public void LogCounter(string category, ImportLogCounterType counterType, int value)
        {
            ImportLogCounter counter = new ImportLogCounter()
            {
                Category = category,
                CounterType = counterType,
                Value = value
            };

            _counters.Add(counter);

            AddLogItem(category, $"New counter for {category} {Enum.GetName(typeof(ImportLogCounterType), counterType)}: {value}", "Not Set", ImportLogItemLevel.Counter);
        }

        private void AddLogItem(string category, string message, string recordId, ImportLogItemLevel level)
        {
            ImportLogItem newItem = new ImportLogItem()
            {
                Category = category,
                Message = message,
                RecordId = recordId,
                Time = DateTime.Now,
                Level = level
            };

            _logItems.Add(newItem);

            LogToFile(newItem);
        }

        private void LogToFile(ImportLogItem logItem)
        {
            try
            {
                File.AppendAllText($"Logs\\{StartTime.ToString("yyyy-MM-dd")}.txt", $"{logItem.Time.ToString("s").PadRight(32)}{Enum.GetName(typeof(ImportLogItemLevel), logItem.Level).PadRight(16)}{logItem.Category.PadRight(32)}{logItem.RecordId.PadRight(32)}{logItem.Message}\r\n");
            }
            catch
            {
                // There is no recourse if the logger fails so we ignore the error
            }
        }
    }
}
