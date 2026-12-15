using System.CommandLine;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Abstractions;
using Todo.Application.Tasks;
using Todo.Infrastructure.Persistence;
using Todo.Infrastructure.Repositories;

var services = new ServiceCollection();

services.AddDbContext<TodoDbContext>(options =>
{
    var databasePath = DatabasePathProvider.GetDatabasePath();

    options.UseSqlite($"Data Source={databasePath}");
});

services.AddScoped<ITodoTaskRepository, SqliteTodoTaskRepository>();
services.AddScoped<AddTaskService>();
services.AddScoped<DatabaseInitializer>();

using var serviceProvider = services.BuildServiceProvider();

var rootCommand = new RootCommand("A simple todo application");

var statusCommand = new Command("status", "Shows the current todo status");

statusCommand.SetAction(parseResult => { Console.WriteLine("Todo is ready."); });

rootCommand.Subcommands.Add(statusCommand);
var addCommand = new Command("add", "Add a new task");
var title = new Argument<string>("title");

title.Description = "Title of the task";

addCommand.Add(title);


addCommand.SetAction(parseResult =>
{
    using var scope = serviceProvider.CreateScope();
    var service = scope.ServiceProvider.GetRequiredService<AddTaskService>();

    var initializer = scope.ServiceProvider
        .GetRequiredService<DatabaseInitializer>();

    initializer.Initialize();

    var newTitle = parseResult.GetValue(title);

    try
    {
        service.AddTask(newTitle);
        Console.WriteLine($"Task {newTitle} was added successfully.");
    }
    catch (ArgumentException argumentException)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine($"Failed to add task '{newTitle}'. {argumentException.Message}");
        Console.ResetColor();
    }
});

rootCommand.Subcommands.Add(addCommand);

return rootCommand.Parse(args).Invoke();