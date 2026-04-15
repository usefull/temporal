using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Field
    {
        public Field()
        {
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
            FieldValuePairLinkFirstField = new HashSet<FieldValuePairLink>();
            FieldValuePairLinkSecondField = new HashSet<FieldValuePairLink>();
            FieldValueString = new HashSet<FieldValueString>();
            FieldValueText = new HashSet<FieldValueText>();
            FieldValueVideo = new HashSet<FieldValueVideo>();
            InverseLinkField = new HashSet<Field>();
            ReportFilter = new HashSet<ReportFilter>();
            ReportHeader = new HashSet<ReportHeader>();
            TranslateField = new HashSet<TranslateField>();
        }

        public int FieldId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int FieldGroupId { get; set; }
        public byte Weight { get; set; }
        public string Format { get; set; }
        public int? MinValue { get; set; }
        public int? MaxValue { get; set; }
        public string DefaultValue { get; set; }
        public int FieldTypeId { get; set; }
        public bool Required { get; set; }
        public bool MultiplyValue { get; set; }
        public int? LinkId { get; set; }
        public int? DictionaryId { get; set; }
        public bool ShowInTable { get; set; }
        public bool IsTime { get; set; }
        public bool IsHidden { get; set; }
        public bool IsProtected { get; set; }
        public int? LinkFieldId { get; set; }
        public int? LinkTypeId { get; set; }
        public string Icon { get; set; }
        public int? IconDictionaryField { get; set; }
        public int? AddressField { get; set; }

        public virtual Dictionary Dictionary { get; set; }
        public virtual FieldGroup FieldGroup { get; set; }
        public virtual FieldType FieldType { get; set; }
        public virtual ObjectType Link { get; set; }
        public virtual Field LinkField { get; set; }
        public virtual ObjectType LinkType { get; set; }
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
        public virtual ICollection<FieldValuePairLink> FieldValuePairLinkFirstField { get; set; }
        public virtual ICollection<FieldValuePairLink> FieldValuePairLinkSecondField { get; set; }
        public virtual ICollection<FieldValueString> FieldValueString { get; set; }
        public virtual ICollection<FieldValueText> FieldValueText { get; set; }
        public virtual ICollection<FieldValueVideo> FieldValueVideo { get; set; }
        public virtual ICollection<Field> InverseLinkField { get; set; }
        public virtual ICollection<ReportFilter> ReportFilter { get; set; }
        public virtual ICollection<ReportHeader> ReportHeader { get; set; }
        public virtual ICollection<TranslateField> TranslateField { get; set; }
    }
}
