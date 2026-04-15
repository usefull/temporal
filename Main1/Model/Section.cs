using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Section
    {
        public Section()
        {
            GroupSection = new HashSet<GroupSection>();
            ObjectData = new HashSet<ObjectData>();
            TranslateSection = new HashSet<TranslateSection>();
        }

        public int SectionId { get; set; }
        public int SectionGroupId { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string Description { get; set; }
        public byte Weight { get; set; }
        public string Responsible { get; set; }

        public virtual SectionGroup SectionGroup { get; set; }
        public virtual ICollection<GroupSection> GroupSection { get; set; }
        public virtual ICollection<ObjectData> ObjectData { get; set; }
        public virtual ICollection<TranslateSection> TranslateSection { get; set; }
    }
}
