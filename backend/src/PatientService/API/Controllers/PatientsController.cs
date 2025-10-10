using Microsoft.AspNetCore.Mvc;
using PatientService.Application.DTOs;
using PatientService.Application.Services;
using Shared.Common.Exceptions;

namespace PatientService.API.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly PatientAppService _patientService;
    private readonly ILogger<PatientsController> _logger;

    public PatientsController(PatientAppService patientService, ILogger<PatientsController> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _patientService.CreatePatientAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPatient(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _patientService.GetPatientAsync(id, cancellationToken);
            return Ok(patient);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Patient with id {id} not found" });
        }
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePatient(Guid id, [FromBody] UpdatePatientDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _patientService.UpdatePatientAsync(id, dto, cancellationToken);
            return Ok(patient);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Patient with id {id} not found" });
        }
    }

    [HttpGet("{id}/medications")]
    [ProducesResponseType(typeof(IEnumerable<MedicationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMedications(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var medications = await _patientService.GetMedicationsAsync(id, cancellationToken);
            return Ok(medications);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Patient with id {id} not found" });
        }
    }

    [HttpPost("{id}/medications")]
    [ProducesResponseType(typeof(MedicationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddMedication(Guid id, [FromBody] CreateMedicationDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var medication = await _patientService.AddMedicationAsync(id, dto, cancellationToken);
            return CreatedAtAction(nameof(GetMedications), new { id }, medication);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Patient with id {id} not found" });
        }
    }
}
