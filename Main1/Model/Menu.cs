using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Menu
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int? ParentId { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public byte Weight { get; set; }
    }
}
