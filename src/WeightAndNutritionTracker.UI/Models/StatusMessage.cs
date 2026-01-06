namespace WeightAndNutritionTracker.UI.Models;

public class StatusMessage
{
    public DateTime Timestamp { get; set; }
    public string Message { get; set; } = string.Empty;
    public StatusMessageType Type { get; set; }
    
    public string DisplayMessage => $"[{Timestamp:HH:mm:ss}] {Message}";
}

public enum StatusMessageType
{
    Info,
    Success,
    Warning,
    Error
}