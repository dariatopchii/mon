using Domain.Dtos;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Api.Controllers;

[ApiController]
[Route("api/users/{userId:int}/todos")]
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodosController(TodoService todoService) => _todoService = todoService;

    [HttpGet]
    public async Task<IActionResult> GetAllForUser(int userId, CancellationToken ct)
    {
        try
        {
            return Ok(await _todoService.GetByUserAsync(userId, ct));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int userId, int id, CancellationToken ct)
    {
        try
        {
            var item = await _todoService.GetByIdForUserAsync(userId, id, ct);
            return item is null ? NotFound() : Ok(item);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(int userId, [FromBody] TodoCreateDto dto, CancellationToken ct)
    {
        try
        {
            var created = await _todoService.CreateAsync(userId, dto.Title, ct);
            return CreatedAtAction(nameof(GetById), new { userId, id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int userId, int id, [FromBody] TodoUpdateDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _todoService.UpdateForUserAsync(userId, id, dto.Title, dto.IsDone, ct);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int userId, int id, CancellationToken ct)
    {
        try
        {
            var ok = await _todoService.DeleteForUserAsync(userId, id, ct);
            return ok ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}