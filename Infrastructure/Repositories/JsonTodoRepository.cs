using System.Text.Json;
using Domain.Abstractions;
using Domain.Models;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Repositories;

public class JsonTodoRepository : ITodoRepository
{
    private readonly string _filePath;
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public JsonTodoRepository(IOptions<JsonStoreOptions> options)
    {
        _filePath = options.Value.TodosFilePath;
    }

    public async Task<List<TodoItem>> GetAllAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            return await LoadUnsafeAsync(ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TodoItem?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            return items.FirstOrDefault(x => x.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TodoItem> AddAsync(int userId, string title, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            var nextId = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;

            var item = new TodoItem
            {
                Id = nextId,
                UserId = userId,                 // <-- важно
                Title = title.Trim(),
                IsDone = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            items.Add(item);
            await SaveUnsafeAsync(items, ct);
            return item;
        }
        finally { _lock.Release(); }
    }


    public async Task<TodoItem?> UpdateAsync(int id, string title, bool isDone, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item is null) return null;

            item.Title = title.Trim();
            item.IsDone = isDone;

            await SaveUnsafeAsync(items, ct);
            return item;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            var removed = items.RemoveAll(x => x.Id == id) > 0;
            if (removed) await SaveUnsafeAsync(items, ct);
            return removed;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<TodoItem>> LoadUnsafeAsync(CancellationToken ct)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(_filePath))
            return new List<TodoItem>();

        var json = await File.ReadAllTextAsync(_filePath, ct);
        return JsonSerializer.Deserialize<List<TodoItem>>(json) ?? new List<TodoItem>();
    }

    private async Task SaveUnsafeAsync(List<TodoItem> items, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json, ct);
    }
    
    public async Task<List<TodoItem>> GetByUserAsync(int userId, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            return items.Where(x => x.UserId == userId).OrderByDescending(x => x.Id).ToList();
        }
        finally { _lock.Release(); }
    }

    public async Task<TodoItem?> GetByIdForUserAsync(int userId, int id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            return items.FirstOrDefault(x => x.Id == id && x.UserId == userId);
        }
        finally { _lock.Release(); }
    }

    public async Task<TodoItem?> UpdateForUserAsync(int userId, int id, string title, bool isDone, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            var item = items.FirstOrDefault(x => x.Id == id && x.UserId == userId);
            if (item is null) return null;

            item.Title = title.Trim();
            item.IsDone = isDone;

            await SaveUnsafeAsync(items, ct);
            return item;
        }
        finally { _lock.Release(); }
    }

    public async Task<bool> DeleteForUserAsync(int userId, int id, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var items = await LoadUnsafeAsync(ct);
            var removed = items.RemoveAll(x => x.Id == id && x.UserId == userId) > 0;
            if (removed) await SaveUnsafeAsync(items, ct);
            return removed;
        }
        finally { _lock.Release(); }
    }

}
