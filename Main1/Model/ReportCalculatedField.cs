using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportCalculatedField
    {
        public int ReportCalculatedFieldId { get; set; }
        public int ReportHeaderMasterId { get; set; }
        public int ReportHeaderSlaveId { get; set; }

        public virtual ReportHeader ReportHeaderMaster { get; set; }
        public virtual ReportHeader ReportHeaderSlave { get; set; }
    }
}
