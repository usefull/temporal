using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Culture
    {
        public Culture()
        {
            TranslateConstructor = new HashSet<TranslateConstructor>();
            TranslateData = new HashSet<TranslateData>();
            TranslateFieldValueFormattedText = new HashSet<TranslateFieldValueFormattedText>();
            TranslateFieldValueString = new HashSet<TranslateFieldValueString>();
            TranslateFieldValueText = new HashSet<TranslateFieldValueText>();
            TranslateHelp = new HashSet<TranslateHelp>();
            TranslateMobileApp = new HashSet<TranslateMobileApp>();
            TranslateTag = new HashSet<TranslateTag>();
            Translating = new HashSet<Translating>();
        }

        public int CultureId { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }

        public virtual ICollection<TranslateConstructor> TranslateConstructor { get; set; }
        public virtual ICollection<TranslateData> TranslateData { get; set; }
        public virtual ICollection<TranslateFieldValueFormattedText> TranslateFieldValueFormattedText { get; set; }
        public virtual ICollection<TranslateFieldValueString> TranslateFieldValueString { get; set; }
        public virtual ICollection<TranslateFieldValueText> TranslateFieldValueText { get; set; }
        public virtual ICollection<TranslateHelp> TranslateHelp { get; set; }
        public virtual ICollection<TranslateMobileApp> TranslateMobileApp { get; set; }
        public virtual ICollection<TranslateTag> TranslateTag { get; set; }
        public virtual ICollection<Translating> Translating { get; set; }
    }
}
