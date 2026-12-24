using Microsoft.EntityFrameworkCore;
using Tracker.Api.Demo.Database.Entities;

namespace Tracker.Api.Demo.Database;

public sealed class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
        //Database.EnsureCreated();
    }

    public DbSet<Role> Roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<Role>(builder =>
            {
                builder.ToTable("roles");

                builder.HasKey(c => c.Id)
                    .HasName("id");

                builder.Property(c => c.Id)
                    .HasColumnName("id");

                builder.Property(c => c.Name)
                    .HasColumnName("name");

                builder.Property(c => c.Description)
                    .HasColumnName("description");
            });
    }
}