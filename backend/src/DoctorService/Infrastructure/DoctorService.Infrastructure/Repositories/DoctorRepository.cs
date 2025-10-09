using Microsoft.EntityFrameworkCore;
using DoctorService.Domain.Entities;
using DoctorService.Domain.Interfaces;
using DoctorService.Infrastructure.Data;
using System.Linq.Expressions;

namespace DoctorService.Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly DoctorDbContext _context;

    public DoctorRepository(DoctorDbContext context)
    {
        _context = context;
    }

    public async Task<Doctor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Doctor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Doctors.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Doctor>> FindAsync(Expression<Func<Doctor, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<Doctor> AddAsync(Doctor entity, CancellationToken cancellationToken = default)
    {
        await _context.Doctors.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Doctor entity, CancellationToken cancellationToken = default)
    {
        _context.Doctors.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var doctor = await GetByIdAsync(id, cancellationToken);
        if (doctor != null)
        {
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors.AnyAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<Doctor?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors
            .FirstOrDefaultAsync(d => d.Email == email, cancellationToken);
    }

    public async Task<Doctor?> GetWithAvailabilitiesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors
            .Include(d => d.Availabilities)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Doctor>> GetBySpecialtyAsync(string specialty, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _context.Doctors
            .Where(d => d.Specialty == specialty)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
