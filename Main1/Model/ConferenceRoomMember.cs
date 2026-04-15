using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class ConferenceRoomMember
    {
        public int ConferenceRoomId { get; set; }
        public int UserId { get; set; }

        public virtual ConferenceRoom ConferenceRoom { get; set; }
        public virtual User User { get; set; }
    }
}
