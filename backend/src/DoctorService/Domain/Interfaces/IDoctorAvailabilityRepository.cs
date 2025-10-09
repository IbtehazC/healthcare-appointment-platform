using DoctorService.Domain.Entities;
using Shared.Common.Interfaces;

namespace DoctorService.Domain.Interfaces;

public interface IDoctorAvailabilityRepository : IRepository<DoctorAvailability>
{
    Task<IEnumerable<DoctorAvailability>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task DeleteByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
}
