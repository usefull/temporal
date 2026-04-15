using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class FieldValuePairLink
    {
        public int FieldValuePairLinkId { get; set; }
        public int FirstFieldId { get; set; }
        public int SecondFieldId { get; set; }
        public int FirstObjectId { get; set; }
        public int SecondObjectId { get; set; }
        public string Description { get; set; }
        public int Weight { get; set; }

        public virtual Field FirstField { get; set; }
        public virtual ObjectData FirstObject { get; set; }
        public virtual Field SecondField { get; set; }
        public virtual ObjectData SecondObject { get; set; }
    }
}
