using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class GroupObjectType
    {
        public int GroupId { get; set; }
        public int ObjectTypeId { get; set; }

        public virtual Group Group { get; set; }
        public virtual ObjectType ObjectType { get; set; }
    }
}
