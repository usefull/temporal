using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportCellFormatToType
    {
        public int Id { get; set; }
        public int ReportCellFormatId { get; set; }
        public int FieldTypeId { get; set; }

        public virtual FieldType FieldType { get; set; }
        public virtual ReportCellFormat ReportCellFormat { get; set; }
    }
}
