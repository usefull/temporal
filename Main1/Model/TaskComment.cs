using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TaskComment
    {
        public int TaskCommentId { get; set; }
        public string Text { get; set; }
        public DateTime Created { get; set; }
        public int AuthorId { get; set; }
        public int TaskId { get; set; }

        public virtual User Author { get; set; }
        public virtual Task Task { get; set; }
    }
}
