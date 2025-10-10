namespace PatientService.Application.DTOs;

public class MedicationDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public string? PrescribedBy { get; set; }
    public DateTime? DatePrescribed { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateMedicationDto
{
    public string Name { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public string? PrescribedBy { get; set; }
    public DateTime? DatePrescribed { get; set; }
}

public class UpdateMedicationDto
{
    public string? Name { get; set; }
    public string? Dosage { get; set; }
    public string? Frequency { get; set; }
    public string? Instructions { get; set; }
    public bool? IsActive { get; set; }
}
