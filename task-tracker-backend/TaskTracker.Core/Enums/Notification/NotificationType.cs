namespace TaskTracker.Core.Enums.Notification;

public enum NotificationType
{
    Info,
    Warning,
    Success,
    Error,
    ProjectCreated,
    ProjectUpdated,
    ProjectDeleted,
    ObjectiveCreated,
    ObjectiveUpdated,
    ObjectiveDeleted,
    ObjectiveStatusChanged,
    ObjectivePriorityChanged,
    ObjectiveAssigned,
    CommentAdded,
    CommentDeleted,
    Mention,
    ProjectInvitation,       
    InvitationAccepted,      
    InvitationDeclined,      
    InvitationExpired   
}