using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class PostgresqlDbContext (DbContextOptions<PostgresqlDbContext> opt) : DbContext(opt)
{
    public DbSet<User> Users => Set<User>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PostgresqlDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
