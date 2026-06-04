namespace PJATK_APBD_Cw5_s29792.DTOs;

public record BedAssignmentItemDto
(
    int Id,
    DateTime From,
    DateTime? To,
    BedDetailDto Bed
);