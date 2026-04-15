using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateFieldType
    {
        public int TranslateConstructorId { get; set; }
        public int FieldTypeId { get; set; }

        public virtual FieldType FieldType { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
