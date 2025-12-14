using System.Text.Json;
using Domain.Abstractions;
using Domain.Models;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Repositories;

public class JsonUserRepository : IUserRepository
{
    private readonly string _filePath;
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public JsonUserRepository(IOptions<JsonStoreOptions> options)
    {
        _filePath = options.Value.UsersFilePath;
    }

    public async Task<List<User>> GetAllAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { return await LoadUnsafeAsync(ct); }
        finally { _lock.Release(); }
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try { return (await LoadUnsafeAsync(ct)).FirstOrDefault(x => x.Id == id); }
        finally { _lock.Release(); }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => (await GetByIdAsync(id, ct)) is not null;

    public async Task<User> AddAsync(string name, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var users = await LoadUnsafeAsync(ct);
            var user = new User
            {
                Id = users.Count == 0 ? 1 : users.Max(x => x.Id) + 1,
                Name = name.Trim()
            };
            users.Add(user);
            await SaveUnsafeAsync(users, ct);
            return user;
        }
        finally { _lock.Release(); }
    }

    private async Task<List<User>> LoadUnsafeAsync(CancellationToken ct)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        if (!File.Exists(_filePath)) return new List<User>();
        var json = await File.ReadAllTextAsync(_filePath, ct);
        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }
    
    public async Task<User?> GetByNameAsync(string name, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var users = await LoadUnsafeAsync(ct);
            return users.FirstOrDefault(x =>
                x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        finally { _lock.Release(); }
    }


    private async Task SaveUnsafeAsync(List<User> users, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json, ct);
    }
}
