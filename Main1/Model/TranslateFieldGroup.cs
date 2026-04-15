using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateFieldGroup
    {
        public int TranslateConstructorId { get; set; }
        public int FieldGroupId { get; set; }

        public virtual FieldGroup FieldGroup { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
