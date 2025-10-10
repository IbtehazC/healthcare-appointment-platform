using PatientService.Domain.Entities;
using Shared.Common.Interfaces;

namespace PatientService.Domain.Interfaces;

public interface IMedicationRepository : IRepository<Medication>
{
    Task<IEnumerable<Medication>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Medication>> GetActiveByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
