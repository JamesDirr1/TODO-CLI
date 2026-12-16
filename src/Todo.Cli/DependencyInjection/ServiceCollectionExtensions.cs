using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Abstractions;
using Todo.Application.Tasks;
using Todo.Cli.Execution;
using Todo.Infrastructure.Persistence;
using Todo.Infrastructure.Repositories;

namespace Todo.Cli.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTodoServices(
        this IServiceCollection services)
    {
        services.AddDbContext<TodoDbContext>(options =>
        {
            var databasePath = DatabasePathProvider.GetDatabasePath();

            options.UseSqlite($"Data Source={databasePath}");
        });

        services.AddScoped<ITodoTaskRepository, SqliteTodoTaskRepository>();
        services.AddScoped<AddTaskService>();
        services.AddScoped<DatabaseInitializer>();

        services.AddSingleton<CommandExecutor>();

        return services;
    }
}