using Shared.Common.Models;

namespace PatientService.Domain.Entities;

public class Medication : BaseEntity
{
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public string? PrescribedBy { get; set; }
    public DateTime? DatePrescribed { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Patient Patient { get; set; } = null!;
}
