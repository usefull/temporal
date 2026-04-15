using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportCellFormat
    {
        public ReportCellFormat()
        {
            ReportCellFormatToType = new HashSet<ReportCellFormatToType>();
            ReportHeader = new HashSet<ReportHeader>();
        }

        public int ReportCellFormatId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public virtual ICollection<ReportCellFormatToType> ReportCellFormatToType { get; set; }
        public virtual ICollection<ReportHeader> ReportHeader { get; set; }
    }
}
