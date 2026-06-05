using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw5_s29792.DTOs;
using PJATK_APBD_Cw5_s29792.Enums;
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
    
    public async Task<PatientResponse?> GetByPeselAsync(string pesel, CancellationToken cancellationToken)
    {
        return await ctx.Patients
            .Where(p => p.Pesel == pesel)
            .Select(p => new PatientResponse(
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
                ))
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CreateBedAssignmentResult> AddAsync(
        string pesel,
        CreateBedAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        if (request.To.HasValue && request.To.Value <= request.From)
            return new CreateBedAssignmentResult(AssignBedError.InvalidDateRange, null);
        
        var patient = await ctx.Patients
            .FirstOrDefaultAsync(p => p.Pesel == pesel, cancellationToken);
        if (patient is null)
            return new CreateBedAssignmentResult(AssignBedError.PatientNotFound, null);
        
        var ward = await ctx.Wards
            .FirstOrDefaultAsync(w => w.Name == request.Ward, cancellationToken);
        if (ward is null)
            return new CreateBedAssignmentResult(AssignBedError.WardNotFound, null);
        
        var bedType = await ctx.BedTypes
            .FirstOrDefaultAsync(bt => bt.Name == request.BedType, cancellationToken);
        if (bedType is null)
            return new CreateBedAssignmentResult(AssignBedError.BedTypeNotFound, null);
        
        var reqFrom = request.From;
        var reqTo = request.To;

        var bed = await ctx.Beds
            .Where(b => b.BedTypeId == bedType.Id && b.Room.WardId == ward.Id)
            .Where(b => !b.BedAssignments.Any(ba =>
                (reqTo == null || ba.From < reqTo) &&
                (ba.To == null || ba.To > reqFrom)
                ))
            .OrderBy(b => b.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (bed is null)
            return new CreateBedAssignmentResult(AssignBedError.NoAvailableBed, null);

        var assignment = new BedAssignment
        {
            PatientPesel = patient.Pesel,
            BedId = bed.Id,
            From = request.From,
            To = request.To
        };

        ctx.BedAssignments.Add(assignment);
        await ctx.SaveChangesAsync(cancellationToken);
        
        var createdResponse = await ctx.BedAssignments
            .Where(ba => ba.Id == assignment.Id)
            .Select(ba => new BedAssignmentItemDto(
                ba.Id,
                ba.From,
                ba.To,
                new BedDetailDto(
                    ba.Bed.Id,
                    new BedTypeDetailDto(ba.Bed.BedType.Id, ba.Bed.BedType.Name, ba.Bed.BedType.Description),
                    new RoomDetailDto(
                        ba.Bed.Room.Id,
                        ba.Bed.Room.HasTv,
                        new WardDetailDto(ba.Bed.Room.Ward.Id, ba.Bed.Room.Ward.Name, ba.Bed.Room.Ward.Description)
                    )
                )
            ))
            .FirstAsync(cancellationToken);

        return new CreateBedAssignmentResult(AssignBedError.None, createdResponse);
    }
}