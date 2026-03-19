using Microsoft.AspNetCore.Mvc;
using TheaterTicketSystem.API.DTOs;
using TheaterTicketSystem.API.Repositories;

namespace TheaterTicketSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PerformancesController(PerformanceRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] PerformanceSearchParams p)
        => Ok(await repo.SearchAsync(p));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await repo.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PerformanceCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var created = await repo.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PerformanceUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var updated = await repo.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await repo.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
