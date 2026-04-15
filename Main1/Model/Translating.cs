using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Translating
    {
        public int TranslatingId { get; set; }
        public string ResourceObject { get; set; }
        public string ResourceName { get; set; }
        public string Culture { get; set; }
        public string ResourceValue { get; set; }

        public virtual Culture CultureNavigation { get; set; }
    }
}
