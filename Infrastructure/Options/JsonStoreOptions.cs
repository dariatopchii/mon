namespace Infrastructure.Options;

public class JsonStoreOptions
{
    public string TodosFilePath { get; set; } = "todos.json";
    public string UsersFilePath { get; set; } = "users.json";
}