using PatientService.Domain.Entities;
using Shared.Common.Interfaces;

namespace PatientService.Domain.Interfaces;

public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Patient?> GetWithMedicationsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Patient?> GetWithMedicalHistoryAsync(Guid id, CancellationToken cancellationToken = default);
}
