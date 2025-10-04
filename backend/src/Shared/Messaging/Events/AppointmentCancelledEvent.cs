namespace Shared.Messaging.Events;

/// <summary>
/// Event published when an appointment is cancelled
/// </summary>
public class AppointmentCancelledEvent : IntegrationEvent
{
    /// <summary>
    /// Appointment identifier
    /// </summary>
    public Guid AppointmentId { get; set; }

    /// <summary>
    /// Patient identifier
    /// </summary>
    public Guid PatientId { get; set; }

    /// <summary>
    /// Doctor identifier
    /// </summary>
    public Guid DoctorId { get; set; }

    /// <summary>
    /// Original appointment start time in UTC
    /// </summary>
    public DateTime StartTimeUtc { get; set; }

    /// <summary>
    /// Reason for cancellation
    /// </summary>
    public string? CancellationReason { get; set; }
}
