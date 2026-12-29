using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RequestItem> Requests => Set<RequestItem>();
    public DbSet<SystemItem> Systems => Set<SystemItem>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Status> Statuses => Set<Status>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Status>(e =>
        {
            e.ToTable("statuses");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<SystemItem>(e =>
        {
            e.ToTable("systems");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").IsRequired();
            e.Property(x => x.RoleId).HasColumnName("role_id").IsRequired();
            e.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId);
            e.HasIndex(x => x.Login).IsUnique();
        });

        modelBuilder.Entity<RequestItem>(e =>
        {
            e.ToTable("requests");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Number).HasColumnName("number").HasMaxLength(20).IsRequired();
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            e.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            e.Property(x => x.SystemId).HasColumnName("system_id").IsRequired();
            e.Property(x => x.CustomerId).HasColumnName("customer_id").IsRequired();
            e.Property(x => x.ExecutorId).HasColumnName("executor_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");

            e.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId);
            e.HasOne<SystemItem>().WithMany().HasForeignKey(x => x.SystemId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CustomerId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.ExecutorId);

            e.HasIndex(x => x.StatusId);
            e.HasIndex(x => x.SystemId);
            e.HasIndex(x => x.Number).IsUnique();
        });
    }
}