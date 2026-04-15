using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Group
    {
        public Group()
        {
            GroupObjectData = new HashSet<GroupObjectData>();
            GroupObjectDataSource = new HashSet<GroupObjectDataSource>();
            GroupObjectType = new HashSet<GroupObjectType>();
            GroupPermission = new HashSet<GroupPermission>();
            GroupSection = new HashSet<GroupSection>();
            GroupSectionGroup = new HashSet<GroupSectionGroup>();
            GroupStatus = new HashSet<GroupStatus>();
            GroupUser = new HashSet<GroupUser>();
        }

        public int GroupId { get; set; }
        public string Title { get; set; }

        public virtual ICollection<GroupObjectData> GroupObjectData { get; set; }
        public virtual ICollection<GroupObjectDataSource> GroupObjectDataSource { get; set; }
        public virtual ICollection<GroupObjectType> GroupObjectType { get; set; }
        public virtual ICollection<GroupPermission> GroupPermission { get; set; }
        public virtual ICollection<GroupSection> GroupSection { get; set; }
        public virtual ICollection<GroupSectionGroup> GroupSectionGroup { get; set; }
        public virtual ICollection<GroupStatus> GroupStatus { get; set; }
        public virtual ICollection<GroupUser> GroupUser { get; set; }
    }
}
