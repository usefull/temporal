using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class FieldType
    {
        public FieldType()
        {
            Field = new HashSet<Field>();
            ReportCellFormatToType = new HashSet<ReportCellFormatToType>();
            ReportFilterOperationToType = new HashSet<ReportFilterOperationToType>();
            TranslateFieldType = new HashSet<TranslateFieldType>();
        }

        public int FieldTypeId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string HelpText { get; set; }
        public string SqlType { get; set; }
        public string ClassName { get; set; }
        public bool Format { get; set; }
        public bool MinValue { get; set; }
        public bool MaxValue { get; set; }
        public bool DefaultValue { get; set; }
        public bool Required { get; set; }
        public bool LinkId { get; set; }
        public bool MultiplyValue { get; set; }
        public bool IsTime { get; set; }
        public bool ShowInTable { get; set; }
        public bool DictionaryId { get; set; }
        public bool? Editable { get; set; }
        public bool Ajax { get; set; }
        public bool LinkFieldId { get; set; }
        public bool LinkTypeId { get; set; }
        public bool Icon { get; set; }
        public bool IconDictionaryField { get; set; }
        public bool AddressField { get; set; }

        public virtual ICollection<Field> Field { get; set; }
        public virtual ICollection<ReportCellFormatToType> ReportCellFormatToType { get; set; }
        public virtual ICollection<ReportFilterOperationToType> ReportFilterOperationToType { get; set; }
        public virtual ICollection<TranslateFieldType> TranslateFieldType { get; set; }
    }
}
