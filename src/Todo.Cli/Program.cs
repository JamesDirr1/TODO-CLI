using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Todo.Cli.Commands;
using Todo.Cli.DependencyInjection;

var services = new ServiceCollection().AddTodoServices();

using var serviceProvider = services.BuildServiceProvider();

var rootCommand = new RootCommand("A simple todo application");

rootCommand.Subcommands.Add(StatusCommand.Create());

rootCommand.Subcommands.Add(AddCommand.Create(serviceProvider));

return rootCommand.Parse(args).Invoke();