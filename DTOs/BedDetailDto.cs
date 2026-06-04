namespace PJATK_APBD_Cw5_s29792.DTOs;

public record BedDetailDto(
    int Id,
    BedTypeDetailDto BedType,
    RoomDetailDto RoomDetail
    );