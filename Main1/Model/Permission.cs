using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Permission
    {
        public Permission()
        {
            GroupPermission = new HashSet<GroupPermission>();
        }

        public int Id { get; set; }
        public string Permission1 { get; set; }
        public string Title { get; set; }
        public bool IsSet { get; set; }
        public byte Weight { get; set; }

        public virtual ICollection<GroupPermission> GroupPermission { get; set; }
    }
}
