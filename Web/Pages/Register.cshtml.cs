using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web.Pages;

public class RegisterModel : PageModel
{
    private readonly IHttpClientFactory _http;
    public RegisterModel(IHttpClientFactory http) => _http = http;

    [BindProperty] public string Name { get; set; } = "";
    public string? Error { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var name = (Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            Error = "Enter name";
            return Page();
        }

        var client = _http.CreateClient("Api");
        var resp = await client.PostAsJsonAsync("/api/users/register", new { name });

        if (resp.StatusCode == HttpStatusCode.Conflict)
        {
            Error = "User already exists";
            return Page();
        }

        if (!resp.IsSuccessStatusCode)
        {
            Error = "Registration failed";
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

    public void OnGet() { }

    private record UserResponse(int Id, string Name);
}