using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class FieldGroup
    {
        public FieldGroup()
        {
            Field = new HashSet<Field>();
            TranslateFieldGroup = new HashSet<TranslateFieldGroup>();
        }

        public int FieldGroupId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int ObjectTypeId { get; set; }
        public byte Weight { get; set; }
        public bool ShowTitle { get; set; }

        public virtual ObjectType ObjectType { get; set; }
        public virtual ICollection<Field> Field { get; set; }
        public virtual ICollection<TranslateFieldGroup> TranslateFieldGroup { get; set; }
    }
}
