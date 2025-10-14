using DocumentService.Application.DTOs;
using DocumentService.Application.Interfaces;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Enums;
using DocumentService.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Shared.Common.Exceptions;
using Shared.Messaging.Events;
using Shared.Messaging.Interfaces;

namespace DocumentService.Application.Services;

public class DocumentAppService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IMinioStorageService _storageService;
    private readonly IEventBus _eventBus;

    public DocumentAppService(
        IDocumentRepository documentRepository,
        IMinioStorageService storageService,
        IEventBus eventBus)
    {
        _documentRepository = documentRepository;
        _storageService = storageService;
        _eventBus = eventBus;
    }

    public async Task<DocumentDto> UploadDocumentAsync(
        IFormFile file,
        Guid patientId,
        DocumentType documentType,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            throw new ValidationException("File", "File is required");

        // Upload to MinIO
        using var stream = file.OpenReadStream();
        var storagePath = await _storageService.UploadFileAsync(
            stream, file.FileName, file.ContentType, cancellationToken);

        // Save metadata to database
        var document = new Document
        {
            Id = Guid.NewGuid(),
            PatientId = patientId,
            FileName = file.FileName,
            StoragePath = storagePath,
            FileSize = file.Length,
            ContentType = file.ContentType,
            DocumentType = documentType,
            Status = DocumentStatus.Uploaded,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _documentRepository.AddAsync(document, cancellationToken);

        // Publish event for AI processing
        var documentUploadedEvent = new DocumentUploadedEvent
        {
            DocumentId = created.Id,
            PatientId = created.PatientId,
            FileName = created.FileName,
            StoragePath = created.StoragePath,
            DocumentType = created.DocumentType.ToString()
        };

        await _eventBus.PublishAsync(documentUploadedEvent, cancellationToken);

        return MapToDto(created);
    }

    public async Task<DocumentDto> GetDocumentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _documentRepository.GetByIdAsync(id, cancellationToken);
        if (document == null)
            throw new NotFoundException(nameof(Document), id);

        return MapToDto(document);
    }

    public async Task<IEnumerable<DocumentDto>> GetPatientDocumentsAsync(
        Guid patientId,
        CancellationToken cancellationToken = default)
    {
        var documents = await _documentRepository.GetByPatientIdAsync(patientId, cancellationToken);
        return documents.Select(MapToDto);
    }

    public async Task<Stream> DownloadDocumentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _documentRepository.GetByIdAsync(id, cancellationToken);
        if (document == null)
            throw new NotFoundException(nameof(Document), id);

        return await _storageService.DownloadFileAsync(document.StoragePath, cancellationToken);
    }

    public async Task<DocumentDto> UpdateDocumentAsync(
        Guid id,
        UpdateDocumentDto dto,
        CancellationToken cancellationToken = default)
    {
        var document = await _documentRepository.GetByIdAsync(id, cancellationToken);
        if (document == null)
            throw new NotFoundException(nameof(Document), id);

        document.Status = dto.Status;
        document.ExtractedData = dto.ExtractedData;
        document.ConfidenceScore = dto.ConfidenceScore;
        document.UpdatedAt = DateTime.UtcNow;

        await _documentRepository.UpdateAsync(document, cancellationToken);

        return MapToDto(document);
    }

    private static DocumentDto MapToDto(Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            PatientId = document.PatientId,
            FileName = document.FileName,
            FileSize = document.FileSize,
            ContentType = document.ContentType,
            DocumentType = document.DocumentType,
            Status = document.Status,
            ExtractedData = document.ExtractedData,
            ConfidenceScore = document.ConfidenceScore,
            CreatedAt = document.CreatedAt,
            UpdatedAt = document.UpdatedAt
        };
    }
}
