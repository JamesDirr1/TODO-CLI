using System.CommandLine;

namespace Todo.Cli.Commands;

public static class StatusCommand
{
    public static Command Create()
    {
        var statusCommand = new Command("status", "Shows the current Todo-Cli status");

        statusCommand.SetAction(_ => { Console.WriteLine("Todo-Cli is ready."); });

        return statusCommand;
    }
}