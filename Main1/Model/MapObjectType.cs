using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class MapObjectType
    {
        public MapObjectType()
        {
            MapField = new HashSet<MapField>();
        }

        public int Id { get; set; }
        public int ObjectTypeId { get; set; }
        public string Title { get; set; }
        public int ImpObjectTypeId { get; set; }
        public string ImpObjectTypeHash { get; set; }
        public bool? NeedMap { get; set; }

        public virtual ObjectType ObjectType { get; set; }
        public virtual ICollection<MapField> MapField { get; set; }
    }
}
