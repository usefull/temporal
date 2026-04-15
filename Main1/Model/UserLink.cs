using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class UserLink
    {
        public int UserLinkId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Uri { get; set; }
        public short Weight { get; set; }
        public DateTime Updated { get; set; }
    }
}
