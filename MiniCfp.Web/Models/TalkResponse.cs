namespace MiniCfp.Web.Models;

public record TalkResponse(
    int Id,
    string Title,
    string SpeakerName,
    TalkStatus Status,
    int EventId,
    string EventName);
