using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateSection
    {
        public int TranslateConstructorId { get; set; }
        public int SectionId { get; set; }

        public virtual Section Section { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
