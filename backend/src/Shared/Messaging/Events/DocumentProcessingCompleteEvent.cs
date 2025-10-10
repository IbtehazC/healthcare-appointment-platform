namespace Shared.Messaging.Events;

public class DocumentProcessingCompleteEvent : IntegrationEvent
{
    public Guid DocumentId { get; set; }
    public bool Success { get; set; }
    public string? Error { get; set; }
    public object? ExtractedData { get; set; }
    public double ConfidenceScore { get; set; }
}
