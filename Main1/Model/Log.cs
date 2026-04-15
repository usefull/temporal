using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Log
    {
        public int LogId { get; set; }
        public DateTime Created { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; }
        public string ObjectTitle { get; set; }
        public string UserName { get; set; }
        public string Message { get; set; }
        public string Action { get; set; }

        public virtual User User { get; set; }
    }
}
