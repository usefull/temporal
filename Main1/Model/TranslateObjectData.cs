using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateObjectData
    {
        public int TranslateDataId { get; set; }
        public int ObjectDataId { get; set; }

        public virtual ObjectData ObjectData { get; set; }
        public virtual TranslateData TranslateData { get; set; }
    }
}
