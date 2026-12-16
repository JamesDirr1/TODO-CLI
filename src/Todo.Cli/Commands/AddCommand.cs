using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Tasks;
using Todo.Cli.Execution;

namespace Todo.Cli.Commands;

public static class AddCommand
{
    public static Command Create(CommandExecutor executor)
    {
        var addCommand = new Command("add", "Add a new task");

        var title = new Argument<string>("title");
        title.Description = "Title of the task";

        addCommand.Add(title);

        addCommand.SetAction(parseResult =>
        {
            var newTitle = parseResult.GetValue(title);

            return executor.Execute(provider =>
            {
                provider.GetRequiredService<AddTaskService>().AddTask(newTitle);
                Console.WriteLine($"Task {newTitle} was added successfully.");
                return ExitCodes.Success;
            });
        });

        return addCommand;
    }
}