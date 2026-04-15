using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class NextTaskStatus
    {
        public int TaskStatusId { get; set; }
        public int NextTaskStatusId { get; set; }

        public virtual TaskStatus NextTaskStatusNavigation { get; set; }
        public virtual TaskStatus TaskStatus { get; set; }
    }
}
