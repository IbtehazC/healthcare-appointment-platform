using Microsoft.EntityFrameworkCore;
using PatientService.Domain.Entities;
using PatientService.Domain.Interfaces;
using PatientService.Infrastructure.Data;
using System.Linq.Expressions;

namespace PatientService.Infrastructure.Repositories;

public class MedicationRepository : IMedicationRepository
{
    private readonly PatientDbContext _context;

    public MedicationRepository(PatientDbContext context)
    {
        _context = context;
    }

    public async Task<Medication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Medications.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Medication>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Medications.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Medication>> FindAsync(Expression<Func<Medication, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _context.Medications.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<Medication> AddAsync(Medication entity, CancellationToken cancellationToken = default)
    {
        await _context.Medications.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(Medication entity, CancellationToken cancellationToken = default)
    {
        _context.Medications.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var medication = await GetByIdAsync(id, cancellationToken);
        if (medication != null)
        {
            _context.Medications.Remove(medication);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Medications.AnyAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Medication>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await _context.Medications
            .Where(m => m.PatientId == patientId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Medication>> GetActiveByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        return await _context.Medications
            .Where(m => m.PatientId == patientId && m.IsActive)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
