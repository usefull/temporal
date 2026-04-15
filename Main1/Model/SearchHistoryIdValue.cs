using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class SearchHistoryIdValue
    {
        public int SearchHistoryIdValueId { get; set; }
        public int SearchHistoryFieldValueId { get; set; }
        public int Value { get; set; }
        public string Title { get; set; }

        public virtual SearchHistoryFieldValue SearchHistoryFieldValue { get; set; }
    }
}
