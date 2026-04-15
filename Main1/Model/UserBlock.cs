using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class UserBlock
    {
        public int UserBlockId { get; set; }
        public int UserId { get; set; }
        public int BlockId { get; set; }
        public string Region { get; set; }
        public bool? Show { get; set; }
        public short Weight { get; set; }
        public DateTime Updated { get; set; }

        public virtual Block Block { get; set; }
    }
}
