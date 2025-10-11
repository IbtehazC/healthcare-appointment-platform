using System.ComponentModel.DataAnnotations;
using AppointmentService.Domain.Enums;
using Shared.Common.Models;

namespace AppointmentService.Domain.Entities;

/// <summary>
/// Represents a medical appointment between a patient and a doctor
/// </summary>
public class Appointment : BaseEntity
{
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
    /// Current status of the appointment
    /// </summary>
    public AppointmentStatus Status { get; set; }

    /// <summary>
    /// Reason for the visit
    /// </summary>
    public string ReasonForVisit { get; set; } = string.Empty;

    /// <summary>
    /// Additional notes for the appointment
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Row version for optimistic concurrency control (PostgreSQL xmin)
    /// </summary>
    public uint Version { get; set; }
}
