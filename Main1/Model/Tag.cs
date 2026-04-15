using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Tag
    {
        public Tag()
        {
            ObjectDataTag = new HashSet<ObjectDataTag>();
            TranslateTag = new HashSet<TranslateTag>();
        }

        public int TagId { get; set; }
        public string Value { get; set; }
        public int Weight { get; set; }

        public virtual ICollection<ObjectDataTag> ObjectDataTag { get; set; }
        public virtual ICollection<TranslateTag> TranslateTag { get; set; }
    }
}
