using Microsoft.EntityFrameworkCore;

namespace BlogStarter.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    // DbSets will be added later by team
}