using System.Linq.Expressions;
using AppointmentService.Domain.Entities;
using AppointmentService.Domain.Enums;
using AppointmentService.Domain.Repositories;
using AppointmentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppointmentService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Appointment entity
/// </summary>
public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppointmentDbContext _context;

    public AppointmentRepository(AppointmentDbContext context)
    {
        _context = context;
    }

    public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> FindAsync(
        Expression<Func<Appointment, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Appointment> AddAsync(Appointment entity, CancellationToken cancellationToken = default)
    {
        entity.CreatedAt = DateTime.UtcNow;
        _context.Appointments.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Appointment entity, CancellationToken cancellationToken = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.Appointments.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var appointment = await GetByIdAsync(id, cancellationToken);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .AnyAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(
        Guid patientId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.StartTimeUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetByDoctorIdAsync(
        Guid doctorId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .Where(a => a.DoctorId == doctorId)
            .OrderBy(a => a.StartTimeUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetByDoctorIdAndDateRangeAsync(
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        return await _context.Appointments
            .Where(a => a.DoctorId == doctorId &&
                       a.StartTimeUtc >= startTime &&
                       a.StartTimeUtc < endTime)
            .OrderBy(a => a.StartTimeUtc)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// CRITICAL: Checks for conflicting appointments to prevent double-booking
    /// An appointment conflicts if:
    /// 1. It's for the same doctor
    /// 2. It's not cancelled
    /// 3. The time ranges overlap
    /// </summary>
    public async Task<bool> HasConflictingAppointmentAsync(
        Guid doctorId,
        DateTime startTime,
        DateTime endTime,
        Guid? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        // Query for conflicting appointments
        var query = _context.Appointments
            .Where(a => a.DoctorId == doctorId &&
                       a.Status != AppointmentStatus.Cancelled &&
                       // Check for time overlap: (StartA < EndB) AND (EndA > StartB)
                       a.StartTimeUtc < endTime &&
                       a.EndTimeUtc > startTime);

        // Exclude specific appointment ID (for updates)
        if (excludeAppointmentId.HasValue)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }
}
