using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NPA.CSD.Utilities
{
    public class ImportLogItem
    {
        public DateTime Time { get; set; }
        public string Category { get; set; }
        public string RecordId { get; set; }
        public string Message { get; set; }
        public ImportLogItemLevel Level { get; set; }
    }

    public class ImportLogCounter
    {
        public string Category { get; set; }
        public ImportLogCounterType CounterType { get; set; }
        public int Value { get; set; }
    }

    public enum ImportLogItemLevel
    {
        Information,
        Counter,
        Error
    }

    public enum ImportLogCounterType
    {
        Success,
        Failure
    }
}
