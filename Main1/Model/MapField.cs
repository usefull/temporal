using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class MapField
    {
        public int Id { get; set; }
        public int MapObjectTypeId { get; set; }
        public int FieldId { get; set; }
        public int ObjectTypeId { get; set; }
        public int ImpFieldId { get; set; }
        public string ImpObjectTypeHash { get; set; }
        public int ImpObjectTypeId { get; set; }
        public string ImpFieldTitle { get; set; }

        public virtual MapObjectType MapObjectType { get; set; }
    }
}
