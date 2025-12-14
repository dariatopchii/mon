using Domain.Dtos;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace TodoList.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserService _users;

    public UsersController(UserService users) => _users = users;
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserCreateDto dto, CancellationToken ct)
    {
        var name = (dto.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Name is required.");

        var exists = await _users.LoginAsync(name, ct);
        if (exists != null) return Conflict("User already exists.");

        var created = await _users.CreateAsync(name, ct);
        return Ok(new { created.Id, created.Name });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserCreateDto dto, CancellationToken ct)
    {
        var name = (dto.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Name is required.");

        var user = await _users.LoginAsync(name, ct);
        if (user == null) return NotFound("User not found.");

        return Ok(new { user.Id, user.Name });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _users.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(id, ct);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateDto dto, CancellationToken ct)
    {
        try
        {
            var created = await _users.CreateAsync(dto.Name, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}