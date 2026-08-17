using System;
using System.Collections.Generic;

namespace NPA.CSD.Utilities
{
    public interface IImportLogger
    {
        IEnumerable<ImportLogCounter> Counters { get; }
        DateTime EndTime { get; }
        IEnumerable<ImportLogItem> LogItems { get; }
        DateTime StartTime { get; set; }

        void EndSession();
        void LogCounter(string category, ImportLogCounterType counterType, int value);
        void LogError(string category, Exception ex, string recordId = "Not Set");
        void LogError(string category, string message, string recordId = "Not Set");
        void LogInfo(string category, string message, string recordId = "Not Set");
    }
}