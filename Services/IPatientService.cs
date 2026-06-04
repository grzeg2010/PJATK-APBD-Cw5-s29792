using PJATK_APBD_Cw5_s29792.DTOs;

namespace PJATK_APBD_Cw5_s29792.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientResponse>> GetAllAsync(string? search, CancellationToken cancellationToken);
}