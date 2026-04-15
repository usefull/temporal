using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class GroupSectionGroup
    {
        public int GroupId { get; set; }
        public int SectionGroupId { get; set; }

        public virtual Group Group { get; set; }
        public virtual SectionGroup SectionGroup { get; set; }
    }
}
