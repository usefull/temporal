using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Dictionary
    {
        public Dictionary()
        {
            DictionaryItem = new HashSet<DictionaryItem>();
            Field = new HashSet<Field>();
            TranslateDictionary = new HashSet<TranslateDictionary>();
        }

        public int DictionaryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string TitleEn { get; set; }
        public string DescriptionEn { get; set; }

        public virtual ICollection<DictionaryItem> DictionaryItem { get; set; }
        public virtual ICollection<Field> Field { get; set; }
        public virtual ICollection<TranslateDictionary> TranslateDictionary { get; set; }
    }
}
