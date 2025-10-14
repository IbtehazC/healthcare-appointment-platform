using DocumentService.Domain.Enums;
using Shared.Common.Models;

namespace DocumentService.Domain.Entities;

public class Document : BaseEntity
{
    public Guid PatientId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public DocumentStatus Status { get; set; }
    public string? ExtractedData { get; set; }
    public double? ConfidenceScore { get; set; }
}
