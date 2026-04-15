using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Report
    {
        public Report()
        {
            ReportFileStorage = new HashSet<ReportFileStorage>();
            ReportFilter = new HashSet<ReportFilter>();
            ReportHeader = new HashSet<ReportHeader>();
            ReportSort = new HashSet<ReportSort>();
            ReportSubtotalStyle = new HashSet<ReportSubtotalStyle>();
        }

        public int ReportId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? ObjectTypeId { get; set; }
        public string FileTemplate { get; set; }
        public int? RowBegin { get; set; }
        public int? ColumnBegin { get; set; }

        public  virtual ObjectType ObjectType { get; set; }
        public virtual ICollection<ReportFileStorage> ReportFileStorage { get; set; }
        public virtual ICollection<ReportFilter> ReportFilter { get; set; }
        public virtual ICollection<ReportHeader> ReportHeader { get; set; }
        public virtual ICollection<ReportSort> ReportSort { get; set; }
        public virtual ICollection<ReportSubtotalStyle> ReportSubtotalStyle { get; set; }
    }
}
