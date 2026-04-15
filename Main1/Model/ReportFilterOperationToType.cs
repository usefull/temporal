using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ReportFilterOperationToType
    {
        public int Id { get; set; }
        public int ReportFilterOperationId { get; set; }
        public int FieldTypeId { get; set; }

        public virtual FieldType FieldType { get; set; }
        public virtual ReportFilterOperation ReportFilterOperation { get; set; }
    }
}
