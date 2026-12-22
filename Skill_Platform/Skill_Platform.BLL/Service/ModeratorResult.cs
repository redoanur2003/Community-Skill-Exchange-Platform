namespace Skill_Platform.BLL.Service
{
    //The controller turns this into the HTTP status code
    public enum ModeratorResult
    {
        Success,
        NotFound,
        NotAllowed,
        Invalid,
        Duplicate,
        NotParticipant,
        NotCompleted,
    }
}
