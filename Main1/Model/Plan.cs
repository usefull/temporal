using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Plan
    {
        public Plan()
        {
            Task = new HashSet<Task>();
        }

        public int PlanId { get; set; }
        public DateTime Created { get; set; }
        public string Title { get; set; }
        public string Initiator { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Description { get; set; }
        public int AuthorId { get; set; }
        public int DeptId { get; set; }
        public string Comment { get; set; }
        public DateTime? Removed { get; set; }

        public virtual User Author { get; set; }
        public virtual Dept Dept { get; set; }
        public virtual ICollection<Task> Task { get; set; }
    }
}
