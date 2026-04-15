using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class DictionaryItem
    {
        public DictionaryItem()
        {
            FieldValueDictionary = new HashSet<FieldValueDictionary>();
            TranslateDictionaryItem = new HashSet<TranslateDictionaryItem>();
        }

        public int DictionaryItemId { get; set; }
        public int DictionaryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }

        public virtual Dictionary Dictionary { get; set; }
        public virtual ICollection<FieldValueDictionary> FieldValueDictionary { get; set; }
        public virtual ICollection<TranslateDictionaryItem> TranslateDictionaryItem { get; set; }
    }
}
