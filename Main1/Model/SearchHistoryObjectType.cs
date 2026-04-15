using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class SearchHistoryObjectType
    {
        public int SearchHistoryObjectTypeId { get; set; }
        public int SearchHistoryId { get; set; }
        public int ObjectTypeId { get; set; }
        public string Title { get; set; }

        public virtual SearchHistory SearchHistory { get; set; }
    }
}
