using DoctorService.Domain.Entities;
using Shared.Common.Interfaces;

namespace DoctorService.Domain.Interfaces;

public interface IDoctorRepository : IRepository<Doctor>
{
    Task<Doctor?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Doctor?> GetWithAvailabilitiesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Doctor>> GetBySpecialtyAsync(string specialty, int skip, int take, CancellationToken cancellationToken = default);
}
