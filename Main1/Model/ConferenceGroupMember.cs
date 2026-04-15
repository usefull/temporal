using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ConferenceGroupMember
    {
        public int ConferenceGroupId { get; set; }
        public int UserId { get; set; }

        public virtual ConferenceGroup ConferenceGroup { get; set; }
        public virtual User User { get; set; }
    }
}
