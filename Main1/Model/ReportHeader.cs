using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportHeader
    {
        public ReportHeader()
        {
            ReportCalculatedFieldReportHeaderMaster = new HashSet<ReportCalculatedField>();
            ReportCalculatedFieldReportHeaderSlave = new HashSet<ReportCalculatedField>();
        }

        public int ReportHeaderId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int ReportId { get; set; }
        public int Order { get; set; }
        public int? FieldId { get; set; }
        public int? CalculatedFunctionId { get; set; }
        public int? ReportHeaderTypeId { get; set; }
        public int? ReportCellFormatId { get; set; }

        public virtual ReportCalculatedFunctionType CalculatedFunction { get; set; }
        public virtual Field Field { get; set; }
        public virtual Report Report { get; set; }
        public virtual ReportCellFormat ReportCellFormat { get; set; }
        public virtual ReportHeaderType ReportHeaderType { get; set; }
        public virtual ICollection<ReportCalculatedField> ReportCalculatedFieldReportHeaderMaster { get; set; }
        public virtual ICollection<ReportCalculatedField> ReportCalculatedFieldReportHeaderSlave { get; set; }
    }
}
