using Microsoft.EntityFrameworkCore;
using DoctorService.Domain.Entities;
using DoctorService.Domain.Interfaces;
using DoctorService.Infrastructure.Data;
using System.Linq.Expressions;

namespace DoctorService.Infrastructure.Repositories;

public class DoctorAvailabilityRepository : IDoctorAvailabilityRepository
{
    private readonly DoctorDbContext _context;

    public DoctorAvailabilityRepository(DoctorDbContext context)
    {
        _context = context;
    }

    public async Task<DoctorAvailability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.DoctorAvailabilities.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<DoctorAvailability>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.DoctorAvailabilities.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DoctorAvailability>> FindAsync(Expression<Func<DoctorAvailability, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.DoctorAvailabilities.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<DoctorAvailability> AddAsync(DoctorAvailability entity, CancellationToken cancellationToken = default)
    {
        await _context.DoctorAvailabilities.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(DoctorAvailability entity, CancellationToken cancellationToken = default)
    {
        _context.DoctorAvailabilities.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var availability = await GetByIdAsync(id, cancellationToken);
        if (availability != null)
        {
            _context.DoctorAvailabilities.Remove(availability);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.DoctorAvailabilities.AnyAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<DoctorAvailability>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        return await _context.DoctorAvailabilities
            .Where(a => a.DoctorId == doctorId)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        var availabilities = await _context.DoctorAvailabilities
            .Where(a => a.DoctorId == doctorId)
            .ToListAsync(cancellationToken);

        _context.DoctorAvailabilities.RemoveRange(availabilities);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
