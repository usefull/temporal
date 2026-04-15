using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Dept
    {
        public Dept()
        {
            Plan = new HashSet<Plan>();
            User = new HashSet<User>();
        }

        public int DeptId { get; set; }
        public string Title { get; set; }
        public int? SeniorDeptId { get; set; }
        public string Description { get; set; }

        public virtual ICollection<Plan> Plan { get; set; }
        public virtual ICollection<User> User { get; set; }
    }
}
