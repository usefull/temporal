using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class LogError
    {
        public int LogErrorId { get; set; }
        public DateTime Created { get; set; }
        public int UserId { get; set; }
        public string ExceptionMessage { get; set; }
        public string Type { get; set; }
        public string ObjectTitle { get; set; }
        public string UserName { get; set; }
        public string Message { get; set; }
    }
}
