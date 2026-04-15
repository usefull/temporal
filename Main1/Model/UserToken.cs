using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class UserToken
    {
        public int UserTokenId { get; set; }
        public int UserId { get; set; }
        public byte[] UserKey { get; set; }
        public DateTime? LastConnection { get; set; }
        public string Token { get; set; }

        public virtual User User { get; set; }
    }
}
