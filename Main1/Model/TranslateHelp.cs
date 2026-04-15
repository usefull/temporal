using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateHelp
    {
        public int TranslateHelpId { get; set; }
        public string Key { get; set; }
        public string Culture { get; set; }
        public string Value { get; set; }

        public virtual Culture CultureNavigation { get; set; }
    }
}
