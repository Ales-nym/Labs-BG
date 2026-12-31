using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public static class DbSeeder
{
    public static void SeedUsers(AppDbContext db)
    {
        // 1. Роли
        if (!db.Roles.Any())
        {
            db.Roles.AddRange(
                new Role { Code = "Admin" },
                new Role { Code = "Employee" },
                new Role { Code = "User" }
            );
            db.SaveChanges();
        }

        // 2. Статусы
        if (!db.Statuses.Any())
        {
            db.Statuses.AddRange(
                new Status { Code = "New" },
                new Status { Code = "InProgress" },
                new Status { Code = "Resolved" },
                new Status { Code = "Closed" }
            );
            db.SaveChanges();
        }

        // 3. Системы
        if (!db.Systems.Any())
        {
            db.Systems.AddRange(
                new SystemItem { Name = "CRM-система" },
                new SystemItem { Name = "Jira" },
                new SystemItem { Name = "1С" },
                new SystemItem { Name = "ServiceDesk" },
                new SystemItem { Name = "Битрикс24" },
                new SystemItem { Name = "Корпоративный портал" },
                new SystemItem { Name = "БЦ" },
                new SystemItem { Name = "Microsoft 365" },
                new SystemItem { Name = "GitLab" }
            );
            db.SaveChanges();
        }

        // 4. Пользователи
        if (db.Users.Any()) return;

        var adminRole = db.Roles.First(x => x.Code == "Admin");
        var employeeRole = db.Roles.First(x => x.Code == "Employee");
        var userRole = db.Roles.First(x => x.Code == "User");

        var hasher = new PasswordHasher<User>();

        User Create(string fullName, string login, string password, int roleId)
        {
            var u = new User { FullName = fullName, Login = login, RoleId = roleId };
            u.PasswordHash = hasher.HashPassword(u, password);
            return u;
        }

        db.Users.AddRange(
            Create("Куликова Алеся", "admin", "admin1234", adminRole.Id),
            Create("Иванов Иван Иванович", "IvanovII", "employee123", employeeRole.Id),
            Create("Петров Петр Петрович", "PetrovPP", "employee1234", employeeRole.Id),
            Create("NoName", "UserUU", "user123", userRole.Id),
            Create("YesName", "UserII", "user1234", userRole.Id)
        );
        db.SaveChanges();
    }
}