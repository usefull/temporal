using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Block
    {
        public Block()
        {
            UserBlock = new HashSet<UserBlock>();
        }

        public int BlockId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public byte Weight { get; set; }
        public string Region { get; set; }
        public string Method { get; set; }
        public string Class { get; set; }
        public bool? Show { get; set; }
        public bool ShowToGuest { get; set; }

        public virtual ICollection<UserBlock> UserBlock { get; set; }
    }
}
