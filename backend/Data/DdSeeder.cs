using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Data;

public static class DbSeeder
{
    public static void SeedUsers(AppDbContext db)
    {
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