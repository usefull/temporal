using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class Attendance
    {
        public int AttendanceId { get; set; }
        public int ObjectDataId { get; set; }
        public int ObjectTypeId { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public string Ip { get; set; }
        public string UserAgent { get; set; }

        public virtual ObjectData ObjectData { get; set; }
        public virtual ObjectType ObjectType { get; set; }
        public virtual User User { get; set; }
    }
}
