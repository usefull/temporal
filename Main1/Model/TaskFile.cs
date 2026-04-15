using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TaskFile
    {
        public int FileId { get; set; }
        public string Path { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Weight { get; set; }
        public int TaskId { get; set; }

        public virtual Task Task { get; set; }
    }
}
