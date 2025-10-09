using DoctorService.Domain.Entities;
using Shared.Common.Interfaces;

namespace DoctorService.Domain.Interfaces;

public interface IAvailabilityExceptionRepository : IRepository<AvailabilityException>
{
    Task<IEnumerable<AvailabilityException>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<AvailabilityException?> GetByDoctorIdAndDateAsync(Guid doctorId, DateTime date, CancellationToken cancellationToken = default);
}
