using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportFileStorage
    {
        public Guid ReportFileName { get; set; }
        public int ReportId { get; set; }
        public DateTime TimeCreate { get; set; }
        public long? FileSize { get; set; }
        public int ReportFileStorageId { get; set; }
        public int UserId { get; set; }
        public string Description { get; set; }

        public virtual Report Report { get; set; }
        public virtual User User { get; set; }
    }
}
