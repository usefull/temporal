using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TaskStatus
    {
        public TaskStatus()
        {
            NextTaskStatusNextTaskStatusNavigation = new HashSet<NextTaskStatus>();
            NextTaskStatusTaskStatus = new HashSet<NextTaskStatus>();
            Task = new HashSet<Task>();
        }

        public int TaskStatusId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }

        public virtual ICollection<NextTaskStatus> NextTaskStatusNextTaskStatusNavigation { get; set; }
        public virtual ICollection<NextTaskStatus> NextTaskStatusTaskStatus { get; set; }
        public virtual ICollection<Task> Task { get; set; }
    }
}
