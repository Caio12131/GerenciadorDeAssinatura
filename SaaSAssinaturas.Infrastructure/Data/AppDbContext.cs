using Microsoft.EntityFrameworkCore;
using SaaSAssinaturas.Domain.Entities;

namespace SaaSAssinaturas.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
}
