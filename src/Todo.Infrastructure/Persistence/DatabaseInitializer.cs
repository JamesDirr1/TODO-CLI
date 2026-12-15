using Microsoft.EntityFrameworkCore;

namespace Todo.Infrastructure.Persistence;

public class DatabaseInitializer(TodoDbContext dbContext)
{
    public void Initialize()
    {
        dbContext.Database.Migrate();
    }
}