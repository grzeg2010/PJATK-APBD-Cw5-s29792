namespace PJATK_APBD_Cw5_s29792.DTOs;

public record CreateBedAssignmentRequest(
    DateTime From,
    DateTime? To,
    string BedType,
    string Ward);