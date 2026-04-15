using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportFilterOperation
    {
        public ReportFilterOperation()
        {
            ReportFilter = new HashSet<ReportFilter>();
            ReportFilterOperationToType = new HashSet<ReportFilterOperationToType>();
        }

        public int ReportFilterOperationId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public virtual ICollection<ReportFilter> ReportFilter { get; set; }
        public virtual ICollection<ReportFilterOperationToType> ReportFilterOperationToType { get; set; }
    }
}
