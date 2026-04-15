using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Comment
    {
        public int CommentId { get; set; }
        public int ObjectDataId { get; set; }
        public int? FieldId { get; set; }
        public string Value { get; set; }
        public int? UserId { get; set; }
        public DateTime Created { get; set; }

        public virtual Field Field { get; set; }
        public virtual ObjectData ObjectData { get; set; }
        public virtual  User User { get; set; }
    }
}
