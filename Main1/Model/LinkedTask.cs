using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class LinkedTask
    {
        public int MasterTaskId { get; set; }
        public int SlaveTaskId { get; set; }

        public virtual Task MasterTask { get; set; }
    }
}
