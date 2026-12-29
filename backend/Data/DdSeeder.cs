using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Data;

public static class DbSeeder
{
    public static void SeedUsers(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var customerRole = db.Roles.First(x => x.Code == "Customer");
        var adminRole = db.Roles.First(x => x.Code == "Admin");

        var hasher = new PasswordHasher<User>();

        var customer = new User
        {
            FullName = "Иванов Иван",
            Login = "employee",
            RoleId = customerRole.Id
        };
        customer.PasswordHash = hasher.HashPassword(customer, "employee123");

        var admin = new User
        {
            FullName = "Петров Пётр",
            Login = "admin",
            RoleId = adminRole.Id
        };
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");

        db.Users.AddRange(customer, admin);
        db.SaveChanges();
    }
}