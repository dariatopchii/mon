using Domain.Abstractions;
using Domain.Models;

namespace Services;

public class UserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo) => _repo = repo;

    public Task<List<User>> GetAllAsync(CancellationToken ct = default)
        => _repo.GetAllAsync(ct);

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
        => _repo.GetByIdAsync(id, ct);
    public async Task<User> RegisterAsync(string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        var exists = await _repo.GetByNameAsync(name, ct);
        if (exists != null)
            return exists; 

        return await _repo.AddAsync(name, ct);
    }

    public async Task<User?> LoginAsync(string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return await _repo.GetByNameAsync(name, ct);
    }
    
    public Task<User> CreateAsync(string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");
        return _repo.AddAsync(name, ct);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => _repo.ExistsAsync(id, ct);
}