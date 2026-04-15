using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class GroupObjectData
    {
        public int ObjectDataId { get; set; }
        public int GroupId { get; set; }

        public virtual Group Group { get; set; }
        public virtual ObjectData ObjectData { get; set; }
    }
}
