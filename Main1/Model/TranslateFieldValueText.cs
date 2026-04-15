using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateFieldValueText
    {
        public int TranslateFieldValueTextId { get; set; }
        public int FieldValueTextId { get; set; }
        public string Culture { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }

        public virtual Culture CultureNavigation { get; set; }
        public virtual FieldValueText FieldValueText { get; set; }
    }
}
