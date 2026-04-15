using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateDictionaryItem
    {
        public int TranslateConstructorId { get; set; }
        public int DictionaryItemId { get; set; }

        public virtual DictionaryItem DictionaryItem { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
