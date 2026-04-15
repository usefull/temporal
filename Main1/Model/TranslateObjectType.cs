using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateObjectType
    {
        public int TranslateConstructorId { get; set; }
        public int ObjectTypeId { get; set; }

        public virtual ObjectType ObjectType { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
