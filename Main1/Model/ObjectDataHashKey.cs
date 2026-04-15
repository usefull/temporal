using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectDataHashKey
    {
        public int ObjectDataId { get; set; }
        public int? ObjectTypeId { get; set; }
        public string HashKey { get; set; }

        public virtual ObjectData ObjectData { get; set; }
    }
}
