using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todo.Core.Exceptions;
using Todo.Infrastructure.Persistence;

namespace Todo.Cli.Execution;

public class CommandExecutor(IServiceScopeFactory scopeFactory)
{
    public int Execute(Func<IServiceProvider, int> action)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var initializer = scope.ServiceProvider
                .GetRequiredService<DatabaseInitializer>();

            initializer.Initialize();
            return action(scope.ServiceProvider);
        }
        catch (DomainValidationException domainValidationException)
        {
            Console.Error.WriteLine($"Error: {domainValidationException.Message}");
            return ExitCodes.InvalidInput;
        }
        catch (DbUpdateException dbUpdateException)
        {
            Console.Error.WriteLine($"Failed to save database changes: {dbUpdateException.Message}");
            return ExitCodes.Failure;
        }
        catch (SqliteException sqliteException)
        {
            Console.Error.WriteLine($"Database error: {sqliteException.Message}");
            return ExitCodes.Failure;
        }
    }
}