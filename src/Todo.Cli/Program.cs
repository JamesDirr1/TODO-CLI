using System.CommandLine;
using Todo.Application.Tasks;
using Todo.Core;
using Todo.Infrastructure.Repositories;
using Todo.Infrastructure.Persistence;

var rootCommand = new RootCommand("A simple todo application");

var statusCommand = new Command("status", "Shows the current todo status");

statusCommand.SetAction(parseResult => { Console.WriteLine("Todo is ready."); });

rootCommand.Subcommands.Add(statusCommand);

var addCommand = new Command("add", "Add a new task");
var title = new Argument<string>("title");

title.Description = "Title of the task";

addCommand.Add(title);

var repository = new SqliteTodoTaskRepository(new TodoDbContextFactory().CreateDbContext(["test", "test"]));
var service = new AddTaskService(repository);


addCommand.SetAction(parseResult =>
{
    string? t = parseResult.GetValue(title);
    service.AddTask(t);
    Console.WriteLine("Task added");
});

rootCommand.Subcommands.Add(addCommand);

return rootCommand.Parse(args).Invoke();