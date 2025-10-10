using Shared.Common.Models;

namespace PatientService.Domain.Entities;

public class MedicalHistory : BaseEntity
{
    public Guid PatientId { get; set; }
    public string? Conditions { get; set; } // JSON string of conditions
    public string? Allergies { get; set; } // JSON string of allergies
    public string? Surgeries { get; set; } // JSON string of past surgeries
    public string? FamilyHistory { get; set; } // JSON string of family medical history
    public string? Notes { get; set; }

    // Navigation properties
    public Patient Patient { get; set; } = null!;
}
