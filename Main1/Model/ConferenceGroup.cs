using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ConferenceGroup
    {
        public ConferenceGroup()
        {
            ConferenceGroupMember = new HashSet<ConferenceGroupMember>();
        }

        public int ConferenceGroupId { get; set; }
        public string Title { get; set; }
        public DateTime Created { get; set; }
        public int CreatorId { get; set; }

        public virtual User Creator { get; set; }
        public virtual ICollection<ConferenceGroupMember> ConferenceGroupMember { get; set; }
    }
}
