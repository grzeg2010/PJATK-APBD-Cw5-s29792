using PJATK_APBD_Cw5_s29792.Models;

namespace PJATK_APBD_Cw5_s29792.DTOs;

public record PatientResponse(
    string Pesel, 
    string FirstName,
    string LastName,
    int Age,
    bool Sex,
    IEnumerable<BedAssignmentItemDto> BedAssignments
    );