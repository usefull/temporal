using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateFieldValueFormattedText
    {
        public int TranslateFieldValueFormattedTextId { get; set; }
        public int FieldValueFormattedTextId { get; set; }
        public string Culture { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }

        public virtual Culture CultureNavigation { get; set; }
        public virtual FieldValueFormattedText FieldValueFormattedText { get; set; }
    }
}
