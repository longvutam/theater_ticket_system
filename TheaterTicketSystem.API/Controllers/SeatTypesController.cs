using Microsoft.AspNetCore.Mvc;
using TheaterTicketSystem.API.Repositories;

namespace TheaterTicketSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeatTypesController(SeatTypeRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await repo.GetAllAsync());
}
