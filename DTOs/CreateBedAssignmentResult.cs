using PJATK_APBD_Cw5_s29792.Enums;

namespace PJATK_APBD_Cw5_s29792.DTOs;

public record CreateBedAssignmentResult(
    AssignBedError Error, BedAssignmentItemDto? Created);