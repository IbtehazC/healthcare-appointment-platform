using PatientService.Application.DTOs;
using PatientService.Domain.Entities;
using PatientService.Domain.Interfaces;
using Shared.Common.Exceptions;
using Shared.Common.Models;

namespace PatientService.Application.Services;

public class PatientAppService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMedicationRepository _medicationRepository;

    public PatientAppService(
        IPatientRepository patientRepository,
        IMedicationRepository medicationRepository)
    {
        _patientRepository = patientRepository;
        _medicationRepository = medicationRepository;
    }

    public async Task<PatientDto> GetPatientAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken);
        if (patient == null)
            throw new NotFoundException(nameof(Patient), id);

        return MapToDto(patient);
    }

    public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto, CancellationToken cancellationToken = default)
    {
        // Check if email already exists
        var existing = await _patientRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (existing != null)
            throw new ValidationException("Email", "Patient with this email already exists");

        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = DateTime.SpecifyKind(dto.DateOfBirth, DateTimeKind.Utc),
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            EmergencyContact = dto.EmergencyContact,
            EmergencyContactPhone = dto.EmergencyContactPhone,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _patientRepository.AddAsync(patient, cancellationToken);
        return MapToDto(created);
    }

    public async Task<PatientDto> UpdatePatientAsync(Guid id, UpdatePatientDto dto, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, cancellationToken);
        if (patient == null)
            throw new NotFoundException(nameof(Patient), id);

        if (dto.FirstName != null) patient.FirstName = dto.FirstName;
        if (dto.LastName != null) patient.LastName = dto.LastName;
        if (dto.DateOfBirth.HasValue) patient.DateOfBirth = DateTime.SpecifyKind(dto.DateOfBirth.Value, DateTimeKind.Utc);
        if (dto.Phone != null) patient.Phone = dto.Phone;
        if (dto.Address != null) patient.Address = dto.Address;
        if (dto.EmergencyContact != null) patient.EmergencyContact = dto.EmergencyContact;
        if (dto.EmergencyContactPhone != null) patient.EmergencyContactPhone = dto.EmergencyContactPhone;

        patient.UpdatedAt = DateTime.UtcNow;

        await _patientRepository.UpdateAsync(patient, cancellationToken);
        return MapToDto(patient);
    }

    public async Task<IEnumerable<MedicationDto>> GetMedicationsAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        // Verify patient exists
        var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (patient == null)
            throw new NotFoundException(nameof(Patient), patientId);

        var medications = await _medicationRepository.GetByPatientIdAsync(patientId, cancellationToken);
        return medications.Select(MapMedicationToDto);
    }

    public async Task<MedicationDto> AddMedicationAsync(Guid patientId, CreateMedicationDto dto, CancellationToken cancellationToken = default)
    {
        // Verify patient exists
        var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (patient == null)
            throw new NotFoundException(nameof(Patient), patientId);

        var medication = new Medication
        {
            Id = Guid.NewGuid(),
            PatientId = patientId,
            Name = dto.Name,
            Dosage = dto.Dosage,
            Frequency = dto.Frequency,
            Instructions = dto.Instructions,
            PrescribedBy = dto.PrescribedBy,
            DatePrescribed = dto.DatePrescribed,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _medicationRepository.AddAsync(medication, cancellationToken);
        return MapMedicationToDto(created);
    }

    private static PatientDto MapToDto(Patient patient)
    {
        return new PatientDto
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            Email = patient.Email,
            Phone = patient.Phone,
            Address = patient.Address,
            EmergencyContact = patient.EmergencyContact,
            EmergencyContactPhone = patient.EmergencyContactPhone,
            CreatedAt = patient.CreatedAt,
            UpdatedAt = patient.UpdatedAt
        };
    }

    private static MedicationDto MapMedicationToDto(Medication medication)
    {
        return new MedicationDto
        {
            Id = medication.Id,
            PatientId = medication.PatientId,
            Name = medication.Name,
            Dosage = medication.Dosage,
            Frequency = medication.Frequency,
            Instructions = medication.Instructions,
            PrescribedBy = medication.PrescribedBy,
            DatePrescribed = medication.DatePrescribed,
            IsActive = medication.IsActive,
            CreatedAt = medication.CreatedAt
        };
    }
}
