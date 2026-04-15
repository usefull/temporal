using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectData
    {
        public ObjectData()
        {
            Attendance = new HashSet<Attendance>();
            Comment = new HashSet<Comment>();
            FieldValueAudio = new HashSet<FieldValueAudio>();
            FieldValueBoolean = new HashSet<FieldValueBoolean>();
            FieldValueCurrency = new HashSet<FieldValueCurrency>();
            FieldValueDate = new HashSet<FieldValueDate>();
            FieldValueDictionary = new HashSet<FieldValueDictionary>();
            FieldValueFile = new HashSet<FieldValueFile>();
            FieldValueFloat = new HashSet<FieldValueFloat>();
            FieldValueFormattedText = new HashSet<FieldValueFormattedText>();
            FieldValueGeography = new HashSet<FieldValueGeography>();
            FieldValueImage = new HashSet<FieldValueImage>();
            FieldValueInteger = new HashSet<FieldValueInteger>();
            FieldValueLink = new HashSet<FieldValueLink>();
            FieldValuePairLinkFirstObject = new HashSet<FieldValuePairLink>();
            FieldValuePairLinkSecondObject = new HashSet<FieldValuePairLink>();
            FieldValueString = new HashSet<FieldValueString>();
            FieldValueText = new HashSet<FieldValueText>();
            FieldValueVideo = new HashSet<FieldValueVideo>();
            GroupObjectData = new HashSet<GroupObjectData>();
            ObjectDataRevision = new HashSet<ObjectDataRevision>();
            ObjectDataStatusChange = new HashSet<ObjectDataStatusChange>();
            ObjectDataTag = new HashSet<ObjectDataTag>();
            TranslateObjectData = new HashSet<TranslateObjectData>();
        }

        public int ObjectDataId { get; set; }
        public int ObjectTypeId { get; set; }
        public int? SectionId { get; set; }
        public int UserId { get; set; }
        public DateTime Created { get; set; }
        public string Title { get; set; }
        public int? ObjectDataSourceId { get; set; }
        public int StatusId { get; set; }
        public DateTime Updated { get; set; }

        public virtual ObjectDataSource ObjectDataSource { get; set; }
        public virtual ObjectType ObjectType { get; set; }
        public virtual Section Section { get; set; }
        public virtual Status Status { get; set; }
        public virtual User User { get; set; }
        public virtual ObjectDataHashKey ObjectDataHashKey { get; set; }
        public virtual ICollection<Attendance> Attendance { get; set; }
        public virtual ICollection<Comment> Comment { get; set; }
        public virtual ICollection<FieldValueAudio> FieldValueAudio { get; set; }
        public virtual ICollection<FieldValueBoolean> FieldValueBoolean { get; set; }
        public virtual ICollection<FieldValueCurrency> FieldValueCurrency { get; set; }
        public virtual ICollection<FieldValueDate> FieldValueDate { get; set; }
        public virtual ICollection<FieldValueDictionary> FieldValueDictionary { get; set; }
        public virtual ICollection<FieldValueFile> FieldValueFile { get; set; }
        public virtual ICollection<FieldValueFloat> FieldValueFloat { get; set; }
        public virtual ICollection<FieldValueFormattedText> FieldValueFormattedText { get; set; }
        public virtual ICollection<FieldValueGeography> FieldValueGeography { get; set; }
        public virtual ICollection<FieldValueImage> FieldValueImage { get; set; }
        public virtual ICollection<FieldValueInteger> FieldValueInteger { get; set; }
        public virtual ICollection<FieldValueLink> FieldValueLink { get; set; }
        public virtual ICollection<FieldValuePairLink> FieldValuePairLinkFirstObject { get; set; }
        public virtual ICollection<FieldValuePairLink> FieldValuePairLinkSecondObject { get; set; }
        public virtual ICollection<FieldValueString> FieldValueString { get; set; }
        public virtual ICollection<FieldValueText> FieldValueText { get; set; }
        public virtual ICollection<FieldValueVideo> FieldValueVideo { get; set; }
        public virtual ICollection<GroupObjectData> GroupObjectData { get; set; }
        public virtual ICollection<ObjectDataRevision> ObjectDataRevision { get; set; }
        public virtual ICollection<ObjectDataStatusChange> ObjectDataStatusChange { get; set; }
        public virtual ICollection<ObjectDataTag> ObjectDataTag { get; set; }
        public virtual ICollection<TranslateObjectData> TranslateObjectData { get; set; }
    }
}
