using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace backend.Auth;

public static class AuthHelper
{
    public static User? GetCurrentUser(HttpRequest request, AppDbContext db, JwtService jwt)
    {
        var header = request.Headers["Authorization"].ToString();
        if (string.IsNullOrWhiteSpace(header) || !header.StartsWith("Bearer ")) return null;

        var token = header.Substring("Bearer ".Length).Trim();
        var principal = jwt.Validate(token);
        if (principal == null) return null;

        var idClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(idClaim, out var id)) return null;

        return db.Users.Include(x => x.Role).FirstOrDefault(x => x.Id == id);
    }

    public static bool CheckPassword(User user, string password)
    {
        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }
}