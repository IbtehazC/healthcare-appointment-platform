namespace Shared.Messaging.Events;

/// <summary>
/// Event published when a new appointment is booked
/// </summary>
public class AppointmentBookedEvent : IntegrationEvent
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
    /// Appointment start time in UTC
    /// </summary>
    public DateTime StartTimeUtc { get; set; }

    /// <summary>
    /// Appointment end time in UTC
    /// </summary>
    public DateTime EndTimeUtc { get; set; }

    /// <summary>
    /// Reason for the visit
    /// </summary>
    public string ReasonForVisit { get; set; } = string.Empty;
}
