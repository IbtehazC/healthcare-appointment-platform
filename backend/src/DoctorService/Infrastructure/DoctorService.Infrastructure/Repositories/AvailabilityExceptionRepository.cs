using Microsoft.EntityFrameworkCore;
using DoctorService.Domain.Entities;
using DoctorService.Domain.Interfaces;
using DoctorService.Infrastructure.Data;
using System.Linq.Expressions;

namespace DoctorService.Infrastructure.Repositories;

public class AvailabilityExceptionRepository : IAvailabilityExceptionRepository
{
    private readonly DoctorDbContext _context;

    public AvailabilityExceptionRepository(DoctorDbContext context)
    {
        _context = context;
    }

    public async Task<AvailabilityException?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.AvailabilityExceptions.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<AvailabilityException>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AvailabilityExceptions.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AvailabilityException>> FindAsync(Expression<Func<AvailabilityException, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.AvailabilityExceptions.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<AvailabilityException> AddAsync(AvailabilityException entity, CancellationToken cancellationToken = default)
    {
        await _context.AvailabilityExceptions.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(AvailabilityException entity, CancellationToken cancellationToken = default)
    {
        _context.AvailabilityExceptions.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var exception = await GetByIdAsync(id, cancellationToken);
        if (exception != null)
        {
            _context.AvailabilityExceptions.Remove(exception);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.AvailabilityExceptions.AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<AvailabilityException>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        return await _context.AvailabilityExceptions
            .Where(e => e.DoctorId == doctorId)
            .ToListAsync(cancellationToken);
    }

    public async Task<AvailabilityException?> GetByDoctorIdAndDateAsync(Guid doctorId, DateTime date, CancellationToken cancellationToken = default)
    {
        var dateUtc = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        return await _context.AvailabilityExceptions
            .FirstOrDefaultAsync(e => e.DoctorId == doctorId && e.Date.Date == dateUtc, cancellationToken);
    }
}
