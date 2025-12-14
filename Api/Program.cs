using Infrastructure;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JSON storage path (будет лежать рядом с приложением: bin/.../data/todos.json)
var jsonRoot = Path.Combine(AppContext.BaseDirectory, "data");

// Register layers via DI
builder.Services
    .AddInfrastructure(jsonRoot)
    .AddServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();