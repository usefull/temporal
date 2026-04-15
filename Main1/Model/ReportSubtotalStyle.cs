using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportSubtotalStyle
    {
        public int RteportSubtotalStyleId { get; set; }
        public int? ReportId { get; set; }
        public int? TextSize { get; set; }
        public string BakgroundColor { get; set; }
        public bool? TextBold { get; set; }
        public string StyleName { get; set; }
        public string Border { get; set; }
        public string StyleText { get; set; }

        public virtual Report Report { get; set; }
    }
}
