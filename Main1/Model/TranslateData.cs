using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateData
    {
        public TranslateData()
        {
            TranslateObjectData = new HashSet<TranslateObjectData>();
        }

        public int TranslateDataId { get; set; }
        public string Culture { get; set; }
        public string Title { get; set; }

        public virtual Culture CultureNavigation { get; set; }
        public virtual ICollection<TranslateObjectData> TranslateObjectData { get; set; }
    }
}
