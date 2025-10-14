using DocumentService.Domain.Enums;

namespace DocumentService.Application.DTOs;

public class DocumentDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public DocumentStatus Status { get; set; }
    public string? ExtractedData { get; set; }
    public double? ConfidenceScore { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class UploadDocumentDto
{
    public Guid PatientId { get; set; }
    public DocumentType DocumentType { get; set; }
}

public class UpdateDocumentDto
{
    public DocumentStatus Status { get; set; }
    public string? ExtractedData { get; set; }
    public double? ConfidenceScore { get; set; }
}
