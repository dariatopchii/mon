using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web.Pages;

public class TodosModel : PageModel
{
    private readonly IHttpClientFactory _http;

    public TodosModel(IHttpClientFactory http) => _http = http;

    public int UserId { get; private set; }

    public List<TodoDto> TodoItems { get; private set; } = new();
    public List<TodoDto> DoneItems { get; private set; } = new();

    [BindProperty] public string NewTitle { get; set; } = "";
    [BindProperty] public int EditId { get; set; }
    [BindProperty] public string EditTitle { get; set; } = "";

    public async Task<IActionResult> OnGetAsync()
    {
        if (!TryGetUid(out var uid)) return RedirectToPage("/Login");
        UserId = uid;

        var client = _http.CreateClient("Api");
        var items = await client.GetFromJsonAsync<List<TodoDto>>($"/api/users/{uid}/todos") ?? new();

        TodoItems = items.Where(x => !x.IsDone).OrderByDescending(x => x.Id).ToList();
        DoneItems = items.Where(x => x.IsDone).OrderByDescending(x => x.Id).ToList();
        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (!TryGetUid(out var uid)) return RedirectToPage("/Login");
        var title = (NewTitle ?? "").Trim();
        if (string.IsNullOrWhiteSpace(title)) return RedirectToPage("/Todos");

        var client = _http.CreateClient("Api");
        await client.PostAsJsonAsync($"/api/users/{uid}/todos", new { title });

        return RedirectToPage("/Todos");
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        if (!TryGetUid(out var uid)) return RedirectToPage("/Login");
        var client = _http.CreateClient("Api");

        var item = await client.GetFromJsonAsync<TodoDto>($"/api/users/{uid}/todos/{id}");
        if (item != null)
        {
            await client.PutAsJsonAsync($"/api/users/{uid}/todos/{id}", new { title = item.Title, isDone = !item.IsDone });
        }

        return RedirectToPage("/Todos");
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!TryGetUid(out var uid)) return RedirectToPage("/Login");
        var client = _http.CreateClient("Api");

        await client.DeleteAsync($"/api/users/{uid}/todos/{id}");
        return RedirectToPage("/Todos");
    }

    public async Task<IActionResult> OnPostEditAsync()
    {
        if (!TryGetUid(out var uid)) return RedirectToPage("/Login");
        var title = (EditTitle ?? "").Trim();
        if (string.IsNullOrWhiteSpace(title)) return RedirectToPage("/Todos");

        var client = _http.CreateClient("Api");

        var item = await client.GetFromJsonAsync<TodoDto>($"/api/users/{uid}/todos/{EditId}");
        if (item != null)
        {
            await client.PutAsJsonAsync($"/api/users/{uid}/todos/{EditId}", new { title, isDone = item.IsDone });
        }

        return RedirectToPage("/Todos");
    }

    public IActionResult OnPostLogout()
    {
        Response.Cookies.Delete("uid");
        return RedirectToPage("/Login");
    }

    private bool TryGetUid(out int uid)
    {
        uid = 0;
        if (!Request.Cookies.TryGetValue("uid", out var s)) return false;
        return int.TryParse(s, out uid) && uid > 0;
    }

    public record TodoDto(int Id, int UserId, string Title, bool IsDone);
}
