using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskTracker.Infrastructure.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TaskTrackerDbContext>
{
    public TaskTrackerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TaskTrackerDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=task_tracker;Username=postgres;Password=admin;");
        
        return new TaskTrackerDbContext(optionsBuilder.Options);
    }
}