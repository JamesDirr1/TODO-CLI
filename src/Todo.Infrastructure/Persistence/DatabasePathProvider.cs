namespace Todo.Infrastructure.Persistence;

public static class DatabasePathProvider
{
    public static string GetDatabasePath()
    {
        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        var databaseDirectory = Path.Combine(localAppData, "TodoCli");

        Directory.CreateDirectory(databaseDirectory);

        return Path.Combine(databaseDirectory, "todo.db");
    }
}