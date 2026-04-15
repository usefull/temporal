using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Lock
    {
        public int LockId { get; set; }
        public DateTime Time { get; set; }
        public int UserId { get; set; }
        public int ObjectDataId { get; set; }

        public virtual User User { get; set; }
    }
}
