using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw5_s29792.DTOs;
using PJATK_APBD_Cw5_s29792.Models;

namespace PJATK_APBD_Cw5_s29792.Services;

public class PatientService(HospitalContext ctx) : IPatientService
{
    public async Task<IEnumerable<PatientResponse>> GetAllAsync(string? search, CancellationToken cancellationToken)
    {
        var query = ctx.Patients.AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search));
        }
        
        return await query.Select(p => new PatientResponse(
            p.Pesel,
            p.FirstName,
            p.LastName,
            p.Age,
            p.Sex,
            p.BedAssignments.Select(ba => new BedAssignmentItemDto(
                ba.Id,
                ba.From,
                ba.To,
                new BedDetailDto(
                    ba.Bed.Id,
                    new BedTypeDetailDto(
                        ba.Bed.BedType.Id,
                        ba.Bed.BedType.Name,
                        ba.Bed.BedType.Description
                        ),
                    new RoomDetailDto(
                            ba.Bed.Room.Id,
                            ba.Bed.Room.HasTv,
                            new WardDetailDto(
                                    ba.Bed.Room.Ward.Id,
                                    ba.Bed.Room.Ward.Name,
                                    ba.Bed.Room.Ward.Description
                                    )
                            )
                    )
                )
            )
        )).ToListAsync(cancellationToken);
    }
}