using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class UserLogin
    {
        public int UserLoginId { get; set; }
        public bool Login { get; set; }
        public int UserId { get; set; }
        public DateTime Time { get; set; }
        public string Ip { get; set; }
        public DateTime? SessionEndTime { get; set; }
        public string Browser { get; set; }
        public string System { get; set; }

        public virtual User User { get; set; }
    }
}
