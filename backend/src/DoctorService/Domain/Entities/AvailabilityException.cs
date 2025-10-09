using Shared.Common.Models;

namespace DoctorService.Domain.Entities;

public class AvailabilityException : BaseEntity
{
    public Guid DoctorId { get; set; }
    public DateTime Date { get; set; }
    public bool IsAvailable { get; set; }
    public TimeSpan? CustomStartTime { get; set; }
    public TimeSpan? CustomEndTime { get; set; }
    public string? Reason { get; set; }

    // Navigation property
    public Doctor Doctor { get; set; } = null!;
}
