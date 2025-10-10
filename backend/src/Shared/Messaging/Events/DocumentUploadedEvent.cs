namespace Shared.Messaging.Events;

public class DocumentUploadedEvent : IntegrationEvent
{
    public Guid DocumentId { get; set; }
    public Guid PatientId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty; // "prescription", "lab_result", etc.
}
