using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportSort
    {
        public int ReportSortId { get; set; }
        public int ReportId { get; set; }
        public bool? IsUp { get; set; }
        public string SubtotalMask { get; set; }
        public bool? IsGrouped { get; set; }
        public int? FieldSortId { get; set; }
        public int? FieldPrinSubtotalTitle { get; set; }

        public virtual Report Report { get; set; }
    }
}
