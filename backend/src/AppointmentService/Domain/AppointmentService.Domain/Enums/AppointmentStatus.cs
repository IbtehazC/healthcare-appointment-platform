namespace AppointmentService.Domain.Enums;

/// <summary>
/// Represents the status of an appointment
/// </summary>
public enum AppointmentStatus
{
    /// <summary>
    /// Appointment has been scheduled but not confirmed
    /// </summary>
    Scheduled = 0,

    /// <summary>
    /// Appointment has been confirmed by both parties
    /// </summary>
    Confirmed = 1,

    /// <summary>
    /// Appointment has been cancelled
    /// </summary>
    Cancelled = 2,

    /// <summary>
    /// Appointment has been completed
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Patient did not show up for the appointment
    /// </summary>
    NoShow = 4
}
