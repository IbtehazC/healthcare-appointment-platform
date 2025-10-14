using DocumentService.Application.DTOs;
using DocumentService.Application.Services;
using DocumentService.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;

namespace DocumentService.API.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController : ControllerBase
{
    private readonly DocumentAppService _documentService;

    public DocumentsController(DocumentAppService documentService)
    {
        _documentService = documentService;
    }

    [HttpPost("upload")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadDocument(
        [FromForm] IFormFile file,
        [FromForm] Guid patientId,
        [FromForm] DocumentType documentType,
        CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documentService.UploadDocumentAsync(
                file, patientId, documentType, cancellationToken);
            return CreatedAtAction(nameof(GetDocument), new { id = document.Id }, document);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documentService.GetDocumentAsync(id, cancellationToken);
            return Ok(document);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Document with id {id} not found" });
        }
    }

    [HttpGet("patient/{patientId}")]
    [ProducesResponseType(typeof(IEnumerable<DocumentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPatientDocuments(Guid patientId, CancellationToken cancellationToken)
    {
        var documents = await _documentService.GetPatientDocumentsAsync(patientId, cancellationToken);
        return Ok(documents);
    }

    [HttpGet("{id}/download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadDocument(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documentService.GetDocumentAsync(id, cancellationToken);
            var stream = await _documentService.DownloadDocumentAsync(id, cancellationToken);
            return File(stream, document.ContentType, document.FileName);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Document with id {id} not found" });
        }
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDocument(
        Guid id,
        [FromBody] UpdateDocumentDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documentService.UpdateDocumentAsync(id, dto, cancellationToken);
            return Ok(document);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Document with id {id} not found" });
        }
    }
}
