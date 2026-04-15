using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectDataSource
    {
        public ObjectDataSource()
        {
            GroupObjectDataSource = new HashSet<GroupObjectDataSource>();
            ObjectData = new HashSet<ObjectData>();
            TranslateSource = new HashSet<TranslateSource>();
        }

        public int ObjectDataSourceId { get; set; }
        public string Title { get; set; }
        public string ShortTitle { get; set; }
        public string InformationLevel { get; set; }
        public string Country { get; set; }
        public string Location { get; set; }
        public string Site { get; set; }

        public virtual ICollection<GroupObjectDataSource> GroupObjectDataSource { get; set; }
        public virtual ICollection<ObjectData> ObjectData { get; set; }
        public virtual ICollection<TranslateSource> TranslateSource { get; set; }
    }
}
