using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateSectionGroup
    {
        public int TranslateConstructorId { get; set; }
        public int SectionGroupId { get; set; }

        public virtual SectionGroup SectionGroup { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
