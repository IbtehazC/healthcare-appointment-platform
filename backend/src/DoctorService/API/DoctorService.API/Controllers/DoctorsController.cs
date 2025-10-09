using Microsoft.AspNetCore.Mvc;
using DoctorService.Application.DTOs;
using DoctorService.Application.Services;
using Shared.Common.Exceptions;

namespace DoctorService.API.Controllers;

[ApiController]
[Route("api/doctors")]
public class DoctorsController : ControllerBase
{
    private readonly DoctorAppService _doctorService;
    private readonly ILogger<DoctorsController> _logger;

    public DoctorsController(DoctorAppService doctorService, ILogger<DoctorsController> logger)
    {
        _doctorService = doctorService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _doctorService.CreateDoctorAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDoctor(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _doctorService.GetDoctorAsync(id, cancellationToken);
            return Ok(doctor);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Doctor with id {id} not found" });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DoctorDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDoctors(
        [FromQuery] string? specialty,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var doctors = await _doctorService.GetDoctorsAsync(specialty, skip, take, cancellationToken);
        return Ok(doctors);
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDoctor(Guid id, [FromBody] UpdateDoctorDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _doctorService.UpdateDoctorAsync(id, dto, cancellationToken);
            return Ok(doctor);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Doctor with id {id} not found" });
        }
    }

    [HttpGet("{id}/availability-slots")]
    [ProducesResponseType(typeof(IEnumerable<TimeSlotDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAvailabilitySlots(
        Guid id,
        [FromQuery] DateTime date,
        CancellationToken cancellationToken)
    {
        try
        {
            var slots = await _doctorService.GetAvailabilitySlotsAsync(id, date, cancellationToken);
            return Ok(slots);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Doctor with id {id} not found" });
        }
    }

    [HttpPost("{id}/recurring-schedule")]
    [ProducesResponseType(typeof(IEnumerable<AvailabilityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetRecurringSchedule(
        Guid id,
        [FromBody] List<CreateAvailabilityDto> schedules,
        CancellationToken cancellationToken)
    {
        try
        {
            var availabilities = await _doctorService.SetRecurringScheduleAsync(id, schedules, cancellationToken);
            return Ok(availabilities);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Doctor with id {id} not found" });
        }
    }

    [HttpPost("{id}/availability-exceptions")]
    [ProducesResponseType(typeof(AvailabilityExceptionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddAvailabilityException(
        Guid id,
        [FromBody] CreateAvailabilityExceptionDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var exception = await _doctorService.AddAvailabilityExceptionAsync(id, dto, cancellationToken);
            return CreatedAtAction(nameof(GetDoctor), new { id }, exception);
        }
        catch (NotFoundException)
        {
            return NotFound(new { message = $"Doctor with id {id} not found" });
        }
    }
}
