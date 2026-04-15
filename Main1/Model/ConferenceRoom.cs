using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ConferenceRoom
    {
        public ConferenceRoom()
        {
            ConferenceRoomMember = new HashSet<ConferenceRoomMember>();
        }

        public int ConferenceRoomId { get; set; }
        public string Title { get; set; }
        public DateTime Created { get; set; }
        public int? CreatorId { get; set; }
        public DateTime? Started { get; set; }
        public DateTime? Completed { get; set; }

        public virtual User Creator { get; set; }
        public virtual ICollection<ConferenceRoomMember> ConferenceRoomMember { get; set; }
    }
}
