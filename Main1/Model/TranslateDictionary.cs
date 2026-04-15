using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateDictionary
    {
        public int TranslateConstructorId { get; set; }
        public int DictionaryId { get; set; }

        public virtual Dictionary Dictionary { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
