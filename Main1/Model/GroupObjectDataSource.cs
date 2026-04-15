using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class GroupObjectDataSource
    {
        public int GroupId { get; set; }
        public int ObjectDataSourceId { get; set; }

        public virtual Group Group { get; set; }
        public virtual ObjectDataSource ObjectDataSource { get; set; }
    }
}
