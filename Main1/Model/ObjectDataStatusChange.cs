using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectDataStatusChange
    {
        public int ObjectDataStatusChangeId { get; set; }
        public int UserId { get; set; }
        public int ObjectDataId { get; set; }
        public int StatusId { get; set; }
        public DateTime Updated { get; set; }

        public virtual ObjectData ObjectData { get; set; }
        public virtual Status Status { get; set; }
        public virtual User User { get; set; }
    }
}
