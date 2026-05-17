namespace Summarizer.Api.Models;

public enum NotificationSource 
{ 
    Sms = 0, 
    Email = 1, 
    InApp = 2, 
    ChatThread = 3 
}

public record SummaryRequest(string Content, NotificationSource Source);

public record SummaryResponse(string Summary, bool ContextUsed);

public record NotificationHistory
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public NotificationSource Source { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
