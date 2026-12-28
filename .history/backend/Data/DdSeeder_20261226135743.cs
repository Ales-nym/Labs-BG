using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Data;

public static class DbSeeder
{
    public static void SeedUsers(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var hasher = new PasswordHasher<User>();

        var customer = new User
        {
            FullName = "Иванов Иван",
            Login = "employee",
            Role = "Customer"
        };
        customer.PasswordHash = hasher.HashPassword(customer, "employee123");

        var admin = new User
        {
            FullName = "Петров Пётр",
            Login = "admin",
            Role = "Admin"
        };
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");

        db.Users.AddRange(customer, admin);
        db.SaveChanges();
    }
}