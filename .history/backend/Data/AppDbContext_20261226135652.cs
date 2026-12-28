using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RequestItem> Requests => Set<RequestItem>();
    public DbSet<SystemItem> Systems => Set<SystemItem>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemItem>(e =>
        {
            e.Property(x => x.Login).HasColumnName("login");
            e.Property(x => x.PasswordHash).HasColumnName("password_hash");
            e.ToTable("systems");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.FullName).HasColumnName("full_name");
            e.Property(x => x.Role).HasColumnName("role");
        });

        modelBuilder.Entity<RequestItem>(e =>
        {
            e.ToTable("requests");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Number).HasColumnName("number");
            e.Property(x => x.Title).HasColumnName("title");
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.SystemId).HasColumnName("system_id");
            e.Property(x => x.CustomerId).HasColumnName("customer_id");
            e.Property(x => x.ExecutorId).HasColumnName("executor_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");

            e.HasIndex(x => x.Status);
            e.HasIndex(x => x.SystemId);
        });
    }
}