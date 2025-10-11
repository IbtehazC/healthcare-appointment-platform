using AppointmentService.Domain.Entities;
using Shared.Common.Interfaces;

namespace AppointmentService.Domain.Repositories;

/// <summary>
/// Repository interface for Appointment entity operations
/// </summary>
public interface IAppointmentRepository : IRepository<Appointment>
{
    /// <summary>
    /// Gets all appointments for a specific patient
    /// </summary>
    Task<IEnumerable<Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all appointments for a specific doctor
    /// </summary>
    Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets appointments for a doctor within a specific date range
    /// </summary>
    Task<IEnumerable<Appointment>> GetByDoctorIdAndDateRangeAsync(
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if there is a conflicting appointment for the doctor in the specified time range
    /// CRITICAL: Used for double-booking prevention
    /// </summary>
    /// <param name="doctorId">Doctor identifier</param>
    /// <param name="startTime">Proposed appointment start time</param>
    /// <param name="endTime">Proposed appointment end time</param>
    /// <param name="excludeAppointmentId">Appointment ID to exclude from conflict check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if there is a conflicting appointment, false otherwise</returns>
    Task<bool> HasConflictingAppointmentAsync(
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);
}
