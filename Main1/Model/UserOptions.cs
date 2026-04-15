using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class UserOptions
    {
        public int UserOptionsId { get; set; }
        public int UserId { get; set; }
        public bool? ShowTutorial { get; set; }
        public string Color { get; set; }
        public string AdvancedOptions { get; set; }
        public DateTime Updated { get; set; }
    }
}
