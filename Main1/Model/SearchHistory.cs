using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class SearchHistory
    {
        public SearchHistory()
        {
            SearchHistoryFieldValue = new HashSet<SearchHistoryFieldValue>();
            SearchHistoryObjectType = new HashSet<SearchHistoryObjectType>();
        }

        public int SearchHistoryId { get; set; }
        public DateTime Date { get; set; }
        public string Query { get; set; }
        public int? UserId { get; set; }
        public string JsonConditions { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<SearchHistoryFieldValue> SearchHistoryFieldValue { get; set; }
        public virtual ICollection<SearchHistoryObjectType> SearchHistoryObjectType { get; set; }
    }
}
