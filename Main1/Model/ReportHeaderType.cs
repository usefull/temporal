using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportHeaderType
    {
        public ReportHeaderType()
        {
            ReportHeader = new HashSet<ReportHeader>();
        }

        public int ReportHeaderTypeId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public virtual ICollection<ReportHeader> ReportHeader { get; set; }
    }
}
