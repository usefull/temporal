using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class GroupSection
    {
        public int GroupId { get; set; }
        public int SectionId { get; set; }

        public virtual Group Group { get; set; }
        public virtual Section Section { get; set; }
    }
}
