using Domain.Models;

namespace Domain.Abstractions;

public interface ITodoRepository
{
    Task<List<TodoItem>> GetAllAsync(CancellationToken ct = default);

    Task<List<TodoItem>> GetByUserAsync(int userId, CancellationToken ct = default);
    Task<TodoItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TodoItem?> GetByIdForUserAsync(int userId, int id, CancellationToken ct = default);

    Task<TodoItem> AddAsync(int userId, string title, CancellationToken ct = default);

    Task<TodoItem?> UpdateForUserAsync(int userId, int id, string title, bool isDone, CancellationToken ct = default);
    Task<bool> DeleteForUserAsync(int userId, int id, CancellationToken ct = default);
}