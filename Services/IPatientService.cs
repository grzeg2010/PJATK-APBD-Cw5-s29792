using PJATK_APBD_Cw5_s29792.DTOs;

namespace PJATK_APBD_Cw5_s29792.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientResponse>> GetAllAsync(string? search, CancellationToken cancellationToken);
    
    Task<PatientResponse?> GetByPeselAsync(string pesel, CancellationToken cancellationToken);
    
    Task<CreateBedAssignmentResult> AddAsync(
        string pesel,
        CreateBedAssignmentRequest request,
        CancellationToken cancellationToken);
}