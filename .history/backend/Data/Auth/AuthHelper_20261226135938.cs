using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Auth;

public static class AuthHelper
{
    public static User? GetCurrentUser(HttpRequest request, AppDbContext db, TokenStore store)
    {
        var header = request.Headers["Authorization"].ToString();
        if (string.IsNullOrWhiteSpace(header) || !header.StartsWith("Bearer ")) return null;

        var token = header.Substring("Bearer ".Length).Trim();
        var userId = store.GetUserId(token);
        if (userId == null) return null;

        return db.Users.FirstOrDefault(x => x.Id == userId);
    }

    public static bool CheckPassword(User user, string password)
    {
        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }
}