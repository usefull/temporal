using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class User
    {
        public User()
        {
            Attendance = new HashSet<Attendance>();
            Comment = new HashSet<Comment>();
            ConferenceGroup = new HashSet<ConferenceGroup>();
            ConferenceGroupMember = new HashSet<ConferenceGroupMember>();
            ConferenceRoom = new HashSet<ConferenceRoom>();
            ConferenceRoomMember = new HashSet<ConferenceRoomMember>();
            GroupUser = new HashSet<GroupUser>();
            Lock = new HashSet<Lock>();
            Log = new HashSet<Log>();
            ObjectData = new HashSet<ObjectData>();
            ObjectDataStatusChange = new HashSet<ObjectDataStatusChange>();
            ObjectTypeCreateU = new HashSet<ObjectType>();
            ObjectTypeUpdateU = new HashSet<ObjectType>();
            Plan = new HashSet<Plan>();
            ReportFileStorage = new HashSet<ReportFileStorage>();
            SearchHistory = new HashSet<SearchHistory>();
            Task = new HashSet<Task>();
            TaskComment = new HashSet<TaskComment>();
            TaskPerformer = new HashSet<TaskPerformer>();
            TaskResponsible = new HashSet<TaskResponsible>();
            TaskWatcher = new HashSet<TaskWatcher>();
            UserLogin = new HashSet<UserLogin>();
            UserToken = new HashSet<UserToken>();
        }

        public int UserId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Description { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public DateTime LastLogin { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        public int AccessFailedCount { get; set; }
        public bool ShouldChangePassword { get; set; }
        public bool Deleted { get; set; }
        public int Weight { get; set; }
        public int? DeptId { get; set; }
        public bool CanCreatePlan { get; set; }
        public bool TermsOfUseAccepted { get; set; }

        public virtual Dept Dept { get; set; }
        public virtual ICollection<Attendance> Attendance { get; set; }
        public virtual ICollection<Comment> Comment { get; set; }
        public virtual ICollection<ConferenceGroup> ConferenceGroup { get; set; }
        public virtual ICollection<ConferenceGroupMember> ConferenceGroupMember { get; set; }
        public virtual ICollection<ConferenceRoom> ConferenceRoom { get; set; }
        public virtual ICollection<ConferenceRoomMember> ConferenceRoomMember { get; set; }
        public virtual ICollection<GroupUser> GroupUser { get; set; }
        public virtual ICollection<Lock> Lock { get; set; }
        public virtual ICollection<Log> Log { get; set; }
        public virtual ICollection<ObjectData> ObjectData { get; set; }
        public virtual ICollection<ObjectDataStatusChange> ObjectDataStatusChange { get; set; }
        public virtual ICollection<ObjectType> ObjectTypeCreateU { get; set; }
        public virtual ICollection<ObjectType> ObjectTypeUpdateU { get; set; }
        public virtual ICollection<Plan> Plan { get; set; }
        public virtual ICollection<ReportFileStorage> ReportFileStorage { get; set; }
        public virtual ICollection<SearchHistory> SearchHistory { get; set; }
        public virtual ICollection<Task> Task { get; set; }
        public virtual ICollection<TaskComment> TaskComment { get; set; }
        public virtual ICollection<TaskPerformer> TaskPerformer { get; set; }
        public virtual ICollection<TaskResponsible> TaskResponsible { get; set; }
        public virtual ICollection<TaskWatcher> TaskWatcher { get; set; }
        public virtual ICollection<UserLogin> UserLogin { get; set; }
        public virtual ICollection<UserToken> UserToken { get; set; }
    }
}
