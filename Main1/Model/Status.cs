using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Status
    {
        public Status()
        {
            GroupStatus = new HashSet<GroupStatus>();
            ObjectData = new HashSet<ObjectData>();
            ObjectDataStatusChange = new HashSet<ObjectDataStatusChange>();
        }

        public int StatusId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }

        public virtual ICollection<GroupStatus> GroupStatus { get; set; }
        public virtual ICollection<ObjectData> ObjectData { get; set; }
        public virtual ICollection<ObjectDataStatusChange> ObjectDataStatusChange { get; set; }
    }
}
