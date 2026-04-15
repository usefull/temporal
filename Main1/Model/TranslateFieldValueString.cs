using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateFieldValueString
    {
        public int TranslateFieldValueStringId { get; set; }
        public int FieldValueStringId { get; set; }
        public string Culture { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }

        public virtual Culture CultureNavigation { get; set; }
        public virtual FieldValueString FieldValueString { get; set; }
    }
}
