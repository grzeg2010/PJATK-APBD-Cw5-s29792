using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s29792.DTOs;
using PJATK_APBD_Cw5_s29792.Enums;
using PJATK_APBD_Cw5_s29792.Services;

namespace PJATK_APBD_Cw5_s29792.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(search, cancellationToken));
    }
    
    [HttpGet("{pesel}")]
    public async Task<IActionResult> GetByPesel(string pesel, CancellationToken cancellationToken)
    {
        var patient = await service.GetByPeselAsync(pesel, cancellationToken);

        if (patient is null)
            return NotFound($"Nie znaleziono pacjenta o numerze PESEL '{pesel}'.");

        return Ok(patient);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> Add(string pesel, [FromBody] CreateBedAssignmentRequest request, CancellationToken cancellationToken)
    {
        var result = await service.AddAsync(pesel, request, cancellationToken);
        return result.Error switch
        {
            AssignBedError.InvalidDateRange =>
                BadRequest($"Data zakończenia ({request.To}) musi być późniejsza niż data rozpoczęcia ({request.From})."),
            AssignBedError.PatientNotFound =>
                NotFound($"Nie znaleziono pacjenta o numerze PESEL '{pesel}'."),
            AssignBedError.WardNotFound =>
                NotFound($"Nie znaleziono oddziału o nazwie '{request.Ward}'."),
            AssignBedError.BedTypeNotFound =>
                NotFound($"Nie znaleziono typu łóżka o nazwie '{request.BedType}'."),
            AssignBedError.NoAvailableBed =>
                NotFound($"Brak wolnego łóżka typu '{request.BedType}' w oddziale '{request.Ward}' w okresie od {request.From} do {(request.To?.ToString() ?? "bezterminowo")}."),
            _ =>
                CreatedAtAction(nameof(GetByPesel), new { pesel }, result.Created)
        };
    }
}