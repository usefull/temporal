using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TaskResponsible
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }

        public virtual Task Task { get; set; }
        public virtual User User { get; set; }
    }
}
