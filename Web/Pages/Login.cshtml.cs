using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web.Pages;

public class LoginModel : PageModel
{
    private readonly IHttpClientFactory _http;

    public LoginModel(IHttpClientFactory http) => _http = http;

    [BindProperty] public string Name { get; set; } = "";
    public string? Error { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var name = (Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            Error = "Enter name";
            return Page();
        }

        var client = _http.CreateClient("Api");

        // API DTO (можно оставить локальным в Web)
        var resp = await client.PostAsJsonAsync("/api/users/login", new { name });

        if (!resp.IsSuccessStatusCode)
        {
            Error = "Cannot login/create user";
            return Page();
        }

        var user = await resp.Content.ReadFromJsonAsync<UserResponse>();
        if (user == null)
        {
            Error = "Bad response from API";
            return Page();
        }

        Response.Cookies.Append("uid", user.Id.ToString(), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true
        });

        return RedirectToPage("/Todos");
    }

    private record UserResponse(int Id, string Name);
}