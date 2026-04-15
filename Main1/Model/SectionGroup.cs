using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class SectionGroup
    {
        public SectionGroup()
        {
            GroupSectionGroup = new HashSet<GroupSectionGroup>();
            Section = new HashSet<Section>();
            TranslateSectionGroup = new HashSet<TranslateSectionGroup>();
        }

        public int SectionGroupId { get; set; }
        public int Key { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public byte Weight { get; set; }
        public bool ContainObject { get; set; }

        public virtual ICollection<GroupSectionGroup> GroupSectionGroup { get; set; }
        public virtual ICollection<Section> Section { get; set; }
        public virtual ICollection<TranslateSectionGroup> TranslateSectionGroup { get; set; }
    }
}
