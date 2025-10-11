using AppointmentService.Application.DTOs;
using AppointmentService.Application.Services;
using AppointmentService.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;

namespace AppointmentService.API.Controllers;

/// <summary>
/// API controller for managing appointments
/// </summary>
[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentAppService _appointmentService;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(
        AppointmentAppService appointmentService,
        ILogger<AppointmentsController> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    /// <summary>
    /// Books a new appointment
    /// </summary>
    /// <param name="createDto">Appointment details</param>
    /// <returns>Created appointment</returns>
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> BookAppointment([FromBody] CreateAppointmentDto createDto)
    {
        try
        {
            var appointment = await _appointmentService.BookAppointmentAsync(createDto);
            return CreatedAtAction(
                nameof(GetAppointment),
                new { id = appointment.Id },
                appointment);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error while booking appointment");

            // Return 409 Conflict for double-booking scenarios
            if (ex.Message.Contains("not available") || ex.Message.Contains("conflicting"))
            {
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Appointment Conflict",
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Gets an appointment by ID
    /// </summary>
    /// <param name="id">Appointment ID</param>
    /// <returns>Appointment details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAppointment(Guid id)
    {
        try
        {
            var appointment = await _appointmentService.GetAppointmentAsync(id);
            return Ok(appointment);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Appointment {AppointmentId} not found", id);
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Gets all appointments for a patient
    /// </summary>
    /// <param name="patientId">Patient ID</param>
    /// <returns>List of appointments</returns>
    [HttpGet("patient/{patientId}")]
    [ProducesResponseType(typeof(IEnumerable<AppointmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPatientAppointments(Guid patientId)
    {
        var appointments = await _appointmentService.GetPatientAppointmentsAsync(patientId);
        return Ok(appointments);
    }

    /// <summary>
    /// Gets all appointments for a doctor, optionally filtered by date
    /// </summary>
    /// <param name="doctorId">Doctor ID</param>
    /// <param name="date">Optional date filter (UTC)</param>
    /// <returns>List of appointments</returns>
    [HttpGet("doctor/{doctorId}")]
    [ProducesResponseType(typeof(IEnumerable<AppointmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDoctorAppointments(
        Guid doctorId,
        [FromQuery] DateTime? date = null)
    {
        var appointments = await _appointmentService.GetDoctorAppointmentsAsync(doctorId, date);
        return Ok(appointments);
    }

    /// <summary>
    /// Cancels an appointment
    /// </summary>
    /// <param name="id">Appointment ID</param>
    /// <param name="cancelDto">Cancellation details</param>
    /// <returns>Updated appointment</returns>
    [HttpPatch("{id}/cancel")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelAppointment(
        Guid id,
        [FromBody] CancelAppointmentDto cancelDto)
    {
        try
        {
            var appointment = await _appointmentService.CancelAppointmentAsync(id, cancelDto.Reason);
            return Ok(appointment);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Appointment {AppointmentId} not found", id);
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = ex.Message
            });
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error while cancelling appointment {AppointmentId}", id);

            // Return 409 Conflict for concurrency issues
            if (ex.Message.Contains("modified by another process"))
            {
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Concurrency Conflict",
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Updates the status of an appointment
    /// </summary>
    /// <param name="id">Appointment ID</param>
    /// <param name="request">Status update request</param>
    /// <returns>Updated appointment</returns>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateAppointmentStatus(
        Guid id,
        [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var appointment = await _appointmentService.UpdateAppointmentStatusAsync(id, request.Status);
            return Ok(appointment);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Appointment {AppointmentId} not found", id);
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = ex.Message
            });
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error while updating appointment {AppointmentId} status", id);

            // Return 409 Conflict for concurrency issues
            if (ex.Message.Contains("modified by another process"))
            {
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Concurrency Conflict",
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = ex.Message
            });
        }
    }
}

/// <summary>
/// Request model for updating appointment status
/// </summary>
public class UpdateStatusRequest
{
    public AppointmentStatus Status { get; set; }
}
