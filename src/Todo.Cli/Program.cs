using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Todo.Cli.Commands;
using Todo.Cli.DependencyInjection;
using Todo.Cli.Execution;

var services = new ServiceCollection().AddTodoServices();

using var serviceProvider = services.BuildServiceProvider();

var executor = serviceProvider.GetRequiredService<CommandExecutor>();

var rootCommand = new RootCommand("A simple todo application");

rootCommand.Subcommands.Add(StatusCommand.Create());

rootCommand.Subcommands.Add(AddCommand.Create(executor));

return rootCommand.Parse(args).Invoke();