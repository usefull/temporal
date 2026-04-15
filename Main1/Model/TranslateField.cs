using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateField
    {
        public int TranslateConstructorId { get; set; }
        public int FieldId { get; set; }

        public virtual Field Field { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
