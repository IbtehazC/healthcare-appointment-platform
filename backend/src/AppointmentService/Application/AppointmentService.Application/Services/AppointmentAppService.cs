using AppointmentService.Application.DTOs;
using AppointmentService.Domain.Entities;
using AppointmentService.Domain.Enums;
using AppointmentService.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Common.Exceptions;
using Shared.Messaging.Events;
using Shared.Messaging.Interfaces;

namespace AppointmentService.Application.Services;

/// <summary>
/// Application service for managing appointments
/// </summary>
public class AppointmentAppService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IEventBus _eventBus;
    private readonly ILogger<AppointmentAppService> _logger;

    public AppointmentAppService(
        IAppointmentRepository appointmentRepository,
        IEventBus eventBus,
        ILogger<AppointmentAppService> logger)
    {
        _appointmentRepository = appointmentRepository;
        _eventBus = eventBus;
        _logger = logger;
    }

    /// <summary>
    /// Books a new appointment with critical double-booking prevention
    /// </summary>
    public async Task<AppointmentDto> BookAppointmentAsync(
        CreateAppointmentDto createDto,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Booking appointment for Patient {PatientId} with Doctor {DoctorId} at {StartTime}",
            createDto.PatientId, createDto.DoctorId, createDto.StartTimeUtc);

        // Validate time is in the future
        if (createDto.StartTimeUtc <= DateTime.UtcNow)
        {
            throw new ValidationException("StartTimeUtc", "Appointment start time must be in the future");
        }

        // Validate end time is after start time
        if (createDto.EndTimeUtc <= createDto.StartTimeUtc)
        {
            throw new ValidationException("EndTimeUtc", "Appointment end time must be after start time");
        }

        // CRITICAL: Check for conflicting appointments (double-booking prevention)
        var hasConflict = await _appointmentRepository.HasConflictingAppointmentAsync(
            createDto.DoctorId,
            createDto.StartTimeUtc,
            createDto.EndTimeUtc,
            excludeAppointmentId: null,
            cancellationToken);

        if (hasConflict)
        {
            _logger.LogWarning(
                "Appointment conflict detected for Doctor {DoctorId} at {StartTime}-{EndTime}",
                createDto.DoctorId, createDto.StartTimeUtc, createDto.EndTimeUtc);
            throw new ValidationException(
                "TimeSlot", "The selected time slot is not available. Please choose a different time.");
        }

        // Create appointment entity
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            PatientId = createDto.PatientId,
            DoctorId = createDto.DoctorId,
            StartTimeUtc = createDto.StartTimeUtc,
            EndTimeUtc = createDto.EndTimeUtc,
            Status = AppointmentStatus.Scheduled,
            ReasonForVisit = createDto.ReasonForVisit,
            Notes = createDto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            // Add appointment to repository (within transaction)
            var savedAppointment = await _appointmentRepository.AddAsync(appointment, cancellationToken);

            _logger.LogInformation(
                "Appointment {AppointmentId} booked successfully",
                savedAppointment.Id);

            // Publish AppointmentBookedEvent to RabbitMQ
            var appointmentBookedEvent = new AppointmentBookedEvent
            {
                AppointmentId = savedAppointment.Id,
                PatientId = savedAppointment.PatientId,
                DoctorId = savedAppointment.DoctorId,
                StartTimeUtc = savedAppointment.StartTimeUtc,
                EndTimeUtc = savedAppointment.EndTimeUtc,
                ReasonForVisit = savedAppointment.ReasonForVisit
            };

            await _eventBus.PublishAsync(appointmentBookedEvent, cancellationToken);

            _logger.LogInformation(
                "AppointmentBookedEvent published for Appointment {AppointmentId}",
                savedAppointment.Id);

            return MapToDto(savedAppointment);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex,
                "Concurrency conflict while booking appointment for Doctor {DoctorId}",
                createDto.DoctorId);
            throw new ValidationException(
                "Concurrency", "A conflicting appointment was just booked. Please try again with a different time slot.");
        }
    }

    /// <summary>
    /// Gets an appointment by ID
    /// </summary>
    public async Task<AppointmentDto> GetAppointmentAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (appointment == null)
        {
            throw new NotFoundException($"Appointment with ID {id} not found");
        }

        return MapToDto(appointment);
    }

    /// <summary>
    /// Gets all appointments for a patient
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(
        Guid patientId,
        CancellationToken cancellationToken = default)
    {
        var appointments = await _appointmentRepository.GetByPatientIdAsync(patientId, cancellationToken);
        return appointments.Select(MapToDto).OrderByDescending(a => a.StartTimeUtc);
    }

    /// <summary>
    /// Gets all appointments for a doctor, optionally filtered by date
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsAsync(
        Guid doctorId,
        DateTime? date = null,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Appointment> appointments;

        if (date.HasValue)
        {
            // Get appointments for specific date
            var startOfDay = date.Value.Date;
            var endOfDay = startOfDay.AddDays(1);

            appointments = await _appointmentRepository.GetByDoctorIdAndDateRangeAsync(
                doctorId,
                startOfDay,
                endOfDay,
                cancellationToken);
        }
        else
        {
            // Get all appointments for doctor
            appointments = await _appointmentRepository.GetByDoctorIdAsync(doctorId, cancellationToken);
        }

        return appointments.Select(MapToDto).OrderBy(a => a.StartTimeUtc);
    }

    /// <summary>
    /// Cancels an appointment
    /// </summary>
    public async Task<AppointmentDto> CancelAppointmentAsync(
        Guid id,
        string? reason,
        CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (appointment == null)
        {
            throw new NotFoundException($"Appointment with ID {id} not found");
        }

        if (appointment.Status == AppointmentStatus.Cancelled)
        {
            throw new ValidationException("Status", "Appointment is already cancelled");
        }

        if (appointment.Status == AppointmentStatus.Completed)
        {
            throw new ValidationException("Status", "Cannot cancel a completed appointment");
        }

        _logger.LogInformation(
            "Cancelling appointment {AppointmentId}. Reason: {Reason}",
            id, reason ?? "Not specified");

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.Notes = string.IsNullOrEmpty(appointment.Notes)
            ? $"Cancellation reason: {reason ?? "Not specified"}"
            : $"{appointment.Notes}\nCancellation reason: {reason ?? "Not specified"}";
        appointment.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);

            // Publish AppointmentCancelledEvent to RabbitMQ
            var appointmentCancelledEvent = new AppointmentCancelledEvent
            {
                AppointmentId = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                StartTimeUtc = appointment.StartTimeUtc,
                CancellationReason = reason
            };

            await _eventBus.PublishAsync(appointmentCancelledEvent, cancellationToken);

            _logger.LogInformation(
                "Appointment {AppointmentId} cancelled and event published",
                id);

            return MapToDto(appointment);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex,
                "Concurrency conflict while cancelling appointment {AppointmentId}",
                id);
            throw new ValidationException(
                "Concurrency", "The appointment was modified by another process. Please refresh and try again.");
        }
    }

    /// <summary>
    /// Updates the status of an appointment
    /// </summary>
    public async Task<AppointmentDto> UpdateAppointmentStatusAsync(
        Guid id,
        AppointmentStatus status,
        CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (appointment == null)
        {
            throw new NotFoundException($"Appointment with ID {id} not found");
        }

        _logger.LogInformation(
            "Updating appointment {AppointmentId} status from {OldStatus} to {NewStatus}",
            id, appointment.Status, status);

        appointment.Status = status;
        appointment.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);

            _logger.LogInformation(
                "Appointment {AppointmentId} status updated successfully",
                id);

            return MapToDto(appointment);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex,
                "Concurrency conflict while updating appointment {AppointmentId} status",
                id);
            throw new ValidationException(
                "Concurrency", "The appointment was modified by another process. Please refresh and try again.");
        }
    }

    /// <summary>
    /// Maps Appointment entity to AppointmentDto
    /// </summary>
    private static AppointmentDto MapToDto(Appointment appointment)
    {
        return new AppointmentDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            StartTimeUtc = appointment.StartTimeUtc,
            EndTimeUtc = appointment.EndTimeUtc,
            Status = appointment.Status,
            ReasonForVisit = appointment.ReasonForVisit,
            Notes = appointment.Notes,
            CreatedAt = appointment.CreatedAt,
            UpdatedAt = appointment.UpdatedAt
        };
    }
}
