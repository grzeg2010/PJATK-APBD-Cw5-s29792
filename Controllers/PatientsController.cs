using Microsoft.AspNetCore.Mvc;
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
}

/*
Przygotuj koncówkę /api/patients odpowiadającą na zapytania HTTP GET. Końcówka powinna 
zwrócić dane na temat wszystkich obecnych w bazie pacjentach. Dodatkowo powinna ona 
reagować na opcjonalny parametr żądania “search”, który umożliwia filtrowanie kolekcji 
wynikowej na podstawie stringa przekazanego w zapytaniu. Filtrowanie kolekcji ma się odbywać 
poprzez sprawdzanie wartości firstname oraz lastname, w poszukiwaniu pasujących wartości.
Np. dla rekordów:
1. FirstName=Jan, LastName=Kowalski
2. FirstName=Jakub, LastName=Jankowski
3. FirstName=Joanna, LastName=Doe
Wysłanie zapytania pod ares /api/patients?search=an powinno zwrócić wszystkie powyższe 
rekordy.
Podpowiedź: Do filtrowania wykorzystać instrukcję LIKE oraz wildcardy %.
Wymagany format odpowiedzi znajdziesz w pliku GET.json

*/