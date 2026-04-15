using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportCalculatedFunctionType
    {
        public ReportCalculatedFunctionType()
        {
            ReportHeader = new HashSet<ReportHeader>();
        }

        public int ReportHeaderFunctionTypeId { get; set; }
        public string Title { get; set; }
        public string Value { get; set; }

        public virtual ICollection<ReportHeader> ReportHeader { get; set; }
    }
}
