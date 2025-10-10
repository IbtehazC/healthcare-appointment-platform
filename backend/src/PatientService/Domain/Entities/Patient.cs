using Shared.Common.Models;

namespace PatientService.Domain.Entities;

public class Patient : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyContactPhone { get; set; }

    // Navigation properties
    public ICollection<Medication> Medications { get; set; } = new List<Medication>();
    public MedicalHistory? MedicalHistory { get; set; }
}
