using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class SearchHistoryFieldValue
    {
        public SearchHistoryFieldValue()
        {
            SearchHistoryIdValue = new HashSet<SearchHistoryIdValue>();
        }

        public int SearchHistoryFieldValueId { get; set; }
        public int Order { get; set; }
        public int SearchHistoryId { get; set; }
        public int? FieldId { get; set; }
        public string FieldClassName { get; set; }
        public string FieldTitle { get; set; }
        public string Condition { get; set; }
        public string BoolOperation { get; set; }
        public string Title { get; set; }
        public DateTime? CreatedMin { get; set; }
        public DateTime? CreatedMax { get; set; }
        public DateTime? UpdatedMin { get; set; }
        public DateTime? UpdatedMax { get; set; }
        public string StringValue { get; set; }
        public string FormattedTextValue { get; set; }
        public string TextValue { get; set; }
        public int? IntegerValueMax { get; set; }
        public int? IntegerValueMin { get; set; }
        public double? FloatValueMax { get; set; }
        public double? FloatValueMin { get; set; }
        public int? CurrencyValueMax { get; set; }
        public int? CurrencyValueMin { get; set; }
        public DateTime? DateValueMax { get; set; }
        public DateTime? DateValueMin { get; set; }
        public bool? BooleanValue { get; set; }

        public virtual SearchHistory SearchHistory { get; set; }
        public virtual ICollection<SearchHistoryIdValue> SearchHistoryIdValue { get; set; }
    }
}
