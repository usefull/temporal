using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportFilter
    {
        public int ReportFilterId { get; set; }
        public int ReportId { get; set; }
        public int? ObjectDataFieldId { get; set; }
        public int? OperationId { get; set; }
        public string Value { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? Order { get; set; }
        public bool? DictGroupOperand { get; set; }

        public virtual Field ObjectDataField { get; set; }
        public virtual ReportFilterOperation Operation { get; set; }
        public virtual Report Report { get; set; }
    }
}
