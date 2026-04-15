using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectDataTag
    {
        public int ObjectDataId { get; set; }
        public int TagId { get; set; }

        public virtual ObjectData ObjectData { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
