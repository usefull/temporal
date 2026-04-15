using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class GroupStatus
    {
        public int GroupId { get; set; }
        public int StatusId { get; set; }

        public virtual Group Group { get; set; }
        public virtual Status Status { get; set; }
    }
}
