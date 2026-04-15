using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class FieldValueFormattedText
    {
        public FieldValueFormattedText()
        {
            TranslateFieldValueFormattedText = new HashSet<TranslateFieldValueFormattedText>();
        }

        public int FieldValueFormattedTextId { get; set; }
        public int FieldId { get; set; }
        public int ObjectDataId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int Weight { get; set; }

        public virtual Field Field { get; set; }
        public virtual ObjectData ObjectData { get; set; }
        public virtual ICollection<TranslateFieldValueFormattedText> TranslateFieldValueFormattedText { get; set; }
    }
}
