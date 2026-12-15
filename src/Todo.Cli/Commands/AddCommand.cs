using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Tasks;
using Todo.Infrastructure.Persistence;

namespace Todo.Cli.Commands;

public static class AddCommand
{
    public static Command Create(IServiceProvider serviceProvider)
    {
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

        return addCommand;
    }
}