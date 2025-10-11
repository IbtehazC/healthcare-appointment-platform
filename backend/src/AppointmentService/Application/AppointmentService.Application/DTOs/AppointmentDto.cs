using AppointmentService.Domain.Enums;

namespace AppointmentService.Application.DTOs;

/// <summary>
/// DTO for appointment information
/// </summary>
public class AppointmentDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public AppointmentStatus Status { get; set; }
    public string ReasonForVisit { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// DTO for creating a new appointment
/// </summary>
public class CreateAppointmentDto
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public string ReasonForVisit { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating an appointment
/// </summary>
public class UpdateAppointmentDto
{
    public DateTime? StartTimeUtc { get; set; }
    public DateTime? EndTimeUtc { get; set; }
    public string? ReasonForVisit { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for cancelling an appointment
/// </summary>
public class CancelAppointmentDto
{
    public string? Reason { get; set; }
}
