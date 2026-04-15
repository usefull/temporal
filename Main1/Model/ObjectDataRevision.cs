using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ObjectDataRevision
    {
        public int ObjectDataRevisionId { get; set; }
        public int ObjectDataId { get; set; }
        public int UserId { get; set; }
        public DateTime Created { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string PlainContent { get; set; }

        public virtual ObjectData ObjectData { get; set; }
    }
}
