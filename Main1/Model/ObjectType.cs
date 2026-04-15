using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectType
    {
        public ObjectType()
        {
            Attendance = new HashSet<Attendance>();
            FieldGroup = new HashSet<FieldGroup>();
            FieldLink = new HashSet<Field>();
            FieldLinkType = new HashSet<Field>();
            GroupObjectType = new HashSet<GroupObjectType>();
            MapObjectType = new HashSet<MapObjectType>();
            ObjectData = new HashSet<ObjectData>();
            Report = new HashSet<Report>();
            TranslateObjectType = new HashSet<TranslateObjectType>();
        }

        public int ObjectTypeId { get; set; }
        public string Title { get; set; }
        public string DisplayTitle { get; set; }
        public string Description { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
        public int UpdateUid { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public int CreateUid { get; set; }
        public bool CheckAccess { get; set; }
        public string IconMobile { get; set; }

        public virtual User CreateU { get; set; }
        public virtual User UpdateU { get; set; }
        public virtual ICollection<Attendance> Attendance { get; set; }
        public virtual ICollection<FieldGroup> FieldGroup { get; set; }
        public virtual ICollection<Field> FieldLink { get; set; }
        public virtual ICollection<Field> FieldLinkType { get; set; }
        public virtual ICollection<GroupObjectType> GroupObjectType { get; set; }
        public virtual ICollection<MapObjectType> MapObjectType { get; set; }
        public virtual ICollection<ObjectData> ObjectData { get; set; }
        public virtual ICollection<Report> Report { get; set; }
        public virtual ICollection<TranslateObjectType> TranslateObjectType { get; set; }
    }
}
