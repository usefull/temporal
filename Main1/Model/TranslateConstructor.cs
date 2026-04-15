using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateConstructor
    {
        public TranslateConstructor()
        {
            TranslateDictionary = new HashSet<TranslateDictionary>();
            TranslateDictionaryItem = new HashSet<TranslateDictionaryItem>();
            TranslateField = new HashSet<TranslateField>();
            TranslateFieldGroup = new HashSet<TranslateFieldGroup>();
            TranslateFieldType = new HashSet<TranslateFieldType>();
            TranslateObjectType = new HashSet<TranslateObjectType>();
            TranslateSection = new HashSet<TranslateSection>();
            TranslateSectionGroup = new HashSet<TranslateSectionGroup>();
            TranslateSource = new HashSet<TranslateSource>();
        }

        public int TranslateConstructorId { get; set; }
        public string Culture { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public virtual Culture CultureNavigation { get; set; }
        public virtual ICollection<TranslateDictionary> TranslateDictionary { get; set; }
        public virtual ICollection<TranslateDictionaryItem> TranslateDictionaryItem { get; set; }
        public virtual ICollection<TranslateField> TranslateField { get; set; }
        public virtual ICollection<TranslateFieldGroup> TranslateFieldGroup { get; set; }
        public virtual ICollection<TranslateFieldType> TranslateFieldType { get; set; }
        public virtual ICollection<TranslateObjectType> TranslateObjectType { get; set; }
        public virtual ICollection<TranslateSection> TranslateSection { get; set; }
        public virtual ICollection<TranslateSectionGroup> TranslateSectionGroup { get; set; }
        public virtual ICollection<TranslateSource> TranslateSource { get; set; }
    }
}
