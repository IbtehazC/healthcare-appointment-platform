using Shared.Common.Models;

namespace DoctorService.Domain.Entities;

public class DoctorAvailability : BaseEntity
{
    public Guid DoctorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int SlotDurationMinutes { get; set; }

    // Navigation property
    public Doctor Doctor { get; set; } = null!;
}
