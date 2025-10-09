using DoctorService.Application.DTOs;
using DoctorService.Domain.Entities;
using DoctorService.Domain.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Shared.Common.Exceptions;
using System.Text.Json;

namespace DoctorService.Application.Services;

public class DoctorAppService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IDoctorAvailabilityRepository _availabilityRepository;
    private readonly IAvailabilityExceptionRepository _exceptionRepository;
    private readonly IDistributedCache _cache;

    public DoctorAppService(
        IDoctorRepository doctorRepository,
        IDoctorAvailabilityRepository availabilityRepository,
        IAvailabilityExceptionRepository exceptionRepository,
        IDistributedCache cache)
    {
        _doctorRepository = doctorRepository;
        _availabilityRepository = availabilityRepository;
        _exceptionRepository = exceptionRepository;
        _cache = cache;
    }

    public async Task<DoctorDto> GetDoctorAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, cancellationToken);
        if (doctor == null)
            throw new NotFoundException(nameof(Doctor), id);

        return MapToDto(doctor);
    }

    public async Task<IEnumerable<DoctorDto>> GetDoctorsAsync(string? specialty, int skip = 0, int take = 50, CancellationToken cancellationToken = default)
    {
        IEnumerable<Doctor> doctors;

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            doctors = await _doctorRepository.GetBySpecialtyAsync(specialty, skip, take, cancellationToken);
        }
        else
        {
            doctors = await _doctorRepository.GetAllAsync(cancellationToken);
            doctors = doctors.Skip(skip).Take(take);
        }

        return doctors.Select(MapToDto);
    }

    public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto, CancellationToken cancellationToken = default)
    {
        // Check if email already exists
        var existing = await _doctorRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (existing != null)
            throw new ValidationException("Email", "Doctor with this email already exists");

        var doctor = new Doctor
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Specialty = dto.Specialty,
            Bio = dto.Bio,
            Email = dto.Email,
            Phone = dto.Phone,
            LicenseNumber = dto.LicenseNumber,
            YearsOfExperience = dto.YearsOfExperience,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _doctorRepository.AddAsync(doctor, cancellationToken);
        return MapToDto(created);
    }

    public async Task<DoctorDto> UpdateDoctorAsync(Guid id, UpdateDoctorDto dto, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, cancellationToken);
        if (doctor == null)
            throw new NotFoundException(nameof(Doctor), id);

        if (dto.FirstName != null) doctor.FirstName = dto.FirstName;
        if (dto.LastName != null) doctor.LastName = dto.LastName;
        if (dto.Specialty != null) doctor.Specialty = dto.Specialty;
        if (dto.Bio != null) doctor.Bio = dto.Bio;
        if (dto.Phone != null) doctor.Phone = dto.Phone;
        if (dto.YearsOfExperience.HasValue) doctor.YearsOfExperience = dto.YearsOfExperience.Value;

        doctor.UpdatedAt = DateTime.UtcNow;

        await _doctorRepository.UpdateAsync(doctor, cancellationToken);
        return MapToDto(doctor);
    }

    public async Task<IEnumerable<TimeSlotDto>> GetAvailabilitySlotsAsync(Guid doctorId, DateTime date, CancellationToken cancellationToken = default)
    {
        // Try to get from cache first
        var cacheKey = $"availability_slots_{doctorId}_{date:yyyy-MM-dd}";
        var cachedSlots = await _cache.GetStringAsync(cacheKey, cancellationToken);

        if (!string.IsNullOrEmpty(cachedSlots))
        {
            return JsonSerializer.Deserialize<List<TimeSlotDto>>(cachedSlots) ?? Enumerable.Empty<TimeSlotDto>();
        }

        // Verify doctor exists
        var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
        if (doctor == null)
            throw new NotFoundException(nameof(Doctor), doctorId);

        // Get doctor's regular availability for the day of week
        var availabilities = await _availabilityRepository.GetByDoctorIdAsync(doctorId, cancellationToken);
        var dayAvailability = availabilities.FirstOrDefault(a => a.DayOfWeek == date.DayOfWeek);

        if (dayAvailability == null)
            return Enumerable.Empty<TimeSlotDto>();

        // Check for exceptions on this date
        var exception = await _exceptionRepository.GetByDoctorIdAndDateAsync(doctorId, date.Date, cancellationToken);

        // If there's an exception and doctor is not available, return empty
        if (exception != null && !exception.IsAvailable)
            return Enumerable.Empty<TimeSlotDto>();

        // Use exception times if available, otherwise use regular schedule
        var startTime = exception?.CustomStartTime ?? dayAvailability.StartTime;
        var endTime = exception?.CustomEndTime ?? dayAvailability.EndTime;
        var slotDuration = dayAvailability.SlotDurationMinutes;

        // Generate time slots
        var slots = new List<TimeSlotDto>();
        var currentTime = startTime;

        while (currentTime.Add(TimeSpan.FromMinutes(slotDuration)) <= endTime)
        {
            slots.Add(new TimeSlotDto
            {
                StartTime = date.Date.Add(currentTime),
                EndTime = date.Date.Add(currentTime).AddMinutes(slotDuration),
                IsAvailable = true
            });
            currentTime = currentTime.Add(TimeSpan.FromMinutes(slotDuration));
        }

        // Cache the results for 15 minutes
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(slots), cacheOptions, cancellationToken);

        return slots;
    }

    public async Task<IEnumerable<AvailabilityDto>> SetRecurringScheduleAsync(Guid doctorId, List<CreateAvailabilityDto> schedules, CancellationToken cancellationToken = default)
    {
        // Verify doctor exists
        var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
        if (doctor == null)
            throw new NotFoundException(nameof(Doctor), doctorId);

        // Delete existing availabilities
        await _availabilityRepository.DeleteByDoctorIdAsync(doctorId, cancellationToken);

        // Create new availabilities
        var availabilities = new List<DoctorAvailability>();
        foreach (var schedule in schedules)
        {
            var availability = new DoctorAvailability
            {
                Id = Guid.NewGuid(),
                DoctorId = doctorId,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                SlotDurationMinutes = schedule.SlotDurationMinutes,
                CreatedAt = DateTime.UtcNow
            };
            availabilities.Add(await _availabilityRepository.AddAsync(availability, cancellationToken));
        }

        return availabilities.Select(MapAvailabilityToDto);
    }

    public async Task<AvailabilityExceptionDto> AddAvailabilityExceptionAsync(Guid doctorId, CreateAvailabilityExceptionDto dto, CancellationToken cancellationToken = default)
    {
        // Verify doctor exists
        var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
        if (doctor == null)
            throw new NotFoundException(nameof(Doctor), doctorId);

        var exception = new AvailabilityException
        {
            Id = Guid.NewGuid(),
            DoctorId = doctorId,
            Date = dto.Date.Date, // Ensure only date part
            IsAvailable = dto.IsAvailable,
            CustomStartTime = dto.CustomStartTime,
            CustomEndTime = dto.CustomEndTime,
            Reason = dto.Reason,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _exceptionRepository.AddAsync(exception, cancellationToken);
        return MapExceptionToDto(created);
    }

    private static DoctorDto MapToDto(Doctor doctor)
    {
        return new DoctorDto
        {
            Id = doctor.Id,
            FirstName = doctor.FirstName,
            LastName = doctor.LastName,
            Specialty = doctor.Specialty,
            Bio = doctor.Bio,
            Email = doctor.Email,
            Phone = doctor.Phone,
            LicenseNumber = doctor.LicenseNumber,
            YearsOfExperience = doctor.YearsOfExperience,
            CreatedAt = doctor.CreatedAt,
            UpdatedAt = doctor.UpdatedAt
        };
    }

    private static AvailabilityDto MapAvailabilityToDto(DoctorAvailability availability)
    {
        return new AvailabilityDto
        {
            Id = availability.Id,
            DoctorId = availability.DoctorId,
            DayOfWeek = availability.DayOfWeek,
            StartTime = availability.StartTime,
            EndTime = availability.EndTime,
            SlotDurationMinutes = availability.SlotDurationMinutes,
            CreatedAt = availability.CreatedAt
        };
    }

    private static AvailabilityExceptionDto MapExceptionToDto(AvailabilityException exception)
    {
        return new AvailabilityExceptionDto
        {
            Id = exception.Id,
            DoctorId = exception.DoctorId,
            Date = exception.Date,
            IsAvailable = exception.IsAvailable,
            CustomStartTime = exception.CustomStartTime,
            CustomEndTime = exception.CustomEndTime,
            Reason = exception.Reason,
            CreatedAt = exception.CreatedAt
        };
    }
}
