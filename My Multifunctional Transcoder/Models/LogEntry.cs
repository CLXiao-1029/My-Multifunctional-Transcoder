namespace My_Multifunctional_Transcoder.Models;

public class LogEntry
{
    public string Timestamp { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsError { get; set; }

    public string DisplayText => $"[{Timestamp}] {Message}";
}
