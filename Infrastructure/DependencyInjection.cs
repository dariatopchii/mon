using Domain.Abstractions;
using Infrastructure.Options;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string jsonRoot)
    {
        services.Configure<JsonStoreOptions>(opt =>
        {
            opt.TodosFilePath = Path.Combine(jsonRoot, "todos.json");
            opt.UsersFilePath = Path.Combine(jsonRoot, "users.json");
        });

        services.AddSingleton<ITodoRepository, JsonTodoRepository>();
        services.AddSingleton<IUserRepository, JsonUserRepository>();

        
        return services;
    }
}