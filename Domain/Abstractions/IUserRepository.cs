using Domain.Models;

namespace Domain.Abstractions;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync(CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<User> AddAsync(string name, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}