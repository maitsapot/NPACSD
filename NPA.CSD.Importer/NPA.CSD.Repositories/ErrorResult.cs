using Microsoft.Xrm.Sdk;
using System;
using System.Reflection;
using System.Text;

namespace NPA.CSD.Repositories
{
    public class ErrorResult
    {
        public OperationType OperationType { get; set; }
        public string RecordType { get; set; }
        public string CsdUniqueReference { get; set; }
        public string Identifier { get; set; }
        public string CrmRecordId { get; set; }
        public OrganizationServiceFault Fault { get; set; }
        public Exception Exception { get; set; }

        public ErrorResult()
        {
            RecordType = "General";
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

            return sb.ToString();
        }
    }

    public class InsertErrorResult : ErrorResult
    {
        public InsertErrorResult()
        {
            OperationType = OperationType.Insert;
        }
    }

    public class UpdateErrorResult : ErrorResult
    {
        public UpdateErrorResult()
        {
            OperationType = OperationType.Update;
        }
    }

 

    
}
