var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// API base URL (поставь тот, на котором у тебя реально запускается API)
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("http://localhost:5292"); // <-- поменяй под себя
});

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

app.Run();