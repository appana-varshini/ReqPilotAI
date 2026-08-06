using Microsoft.EntityFrameworkCore;
using ReqPilotAI.Domain.Entities;

namespace ReqPilotAI.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Requirement> Requirements => Set<Requirement>();
}