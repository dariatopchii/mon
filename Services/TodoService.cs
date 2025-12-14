using Domain.Abstractions;
using Domain.Models;

namespace Services;

public class TodoService
{
    private readonly ITodoRepository _todoRepo;
    private readonly UserService _userService;

    public TodoService(ITodoRepository todoRepo, UserService userService)
    {
        _todoRepo = todoRepo;
        _userService = userService;
    }

    public Task<List<TodoItem>> GetAllAsync(CancellationToken ct = default)
        => _todoRepo.GetAllAsync(ct);

    public Task<TodoItem?> GetByIdAsync(int id, CancellationToken ct = default)
        => _todoRepo.GetByIdAsync(id, ct);

    public async Task<TodoItem> CreateAsync(int userId, string title, CancellationToken ct = default)
    {
        if (userId <= 0) throw new ArgumentException("UserId is required.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.");

        var exists = await _userService.ExistsAsync(userId, ct);
        if (!exists) throw new ArgumentException("User does not exist.");

        return await _todoRepo.AddAsync(userId, title, ct);
    }

    public async Task<List<TodoItem>> GetByUserAsync(int userId, CancellationToken ct = default)
    {
        if (userId <= 0) throw new ArgumentException("UserId is required.");

        var exists = await _userService.ExistsAsync(userId, ct);
        if (!exists) throw new ArgumentException("User does not exist.");

        return await _todoRepo.GetByUserAsync(userId, ct);
    }

    public async Task<TodoItem?> GetByIdForUserAsync(int userId, int id, CancellationToken ct = default)
    {
        if (userId <= 0) throw new ArgumentException("UserId is required.");

        var exists = await _userService.ExistsAsync(userId, ct);
        if (!exists) throw new ArgumentException("User does not exist.");

        return await _todoRepo.GetByIdForUserAsync(userId, id, ct);
    }

    public async Task<TodoItem?> UpdateForUserAsync(int userId, int id, string title, bool isDone, CancellationToken ct = default)
    {
        if (userId <= 0) throw new ArgumentException("UserId is required.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.");

        var exists = await _userService.ExistsAsync(userId, ct);
        if (!exists) throw new ArgumentException("User does not exist.");

        return await _todoRepo.UpdateForUserAsync(userId, id, title, isDone, ct);
    }

    public async Task<bool> DeleteForUserAsync(int userId, int id, CancellationToken ct = default)
    {
        if (userId <= 0) throw new ArgumentException("UserId is required.");

        var exists = await _userService.ExistsAsync(userId, ct);
        if (!exists) throw new ArgumentException("User does not exist.");

        return await _todoRepo.DeleteForUserAsync(userId, id, ct);
    }

}