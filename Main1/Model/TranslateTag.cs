using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateTag
    {
        public int TranslateTagId { get; set; }
        public string Culture { get; set; }
        public string Value { get; set; }
        public int? TagId { get; set; }

        public virtual Culture CultureNavigation { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
