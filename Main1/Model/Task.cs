using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Task
    {
        public Task()
        {
            LinkedTask = new HashSet<LinkedTask>();
            TaskComment = new HashSet<TaskComment>();
            TaskFile = new HashSet<TaskFile>();
            TaskPerformer = new HashSet<TaskPerformer>();
            TaskResponsible = new HashSet<TaskResponsible>();
            TaskWatcher = new HashSet<TaskWatcher>();
        }

        public int TaskId { get; set; }
        public string Initiator { get; set; }
        public DateTime? AcceptDate { get; set; }
        public string IncomingNumber { get; set; }
        public string SubscriptionNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public DateTime? HeadEndDate { get; set; }
        public DateTime? DeptEndDate { get; set; }
        public string Resolution { get; set; }
        public string Result { get; set; }
        public int? PlanId { get; set; }
        public int AuthorId { get; set; }
        public int TaskStatusId { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Archival { get; set; }

        public virtual User Author { get; set; }
        public virtual Plan Plan { get; set; }
        public virtual TaskStatus TaskStatus { get; set; }
        public virtual ICollection<LinkedTask> LinkedTask { get; set; }
        public virtual ICollection<TaskComment> TaskComment { get; set; }
        public virtual ICollection<TaskFile> TaskFile { get; set; }
        public virtual ICollection<TaskPerformer> TaskPerformer { get; set; }
        public virtual ICollection<TaskResponsible> TaskResponsible { get; set; }
        public virtual ICollection<TaskWatcher> TaskWatcher { get; set; }
    }
}
