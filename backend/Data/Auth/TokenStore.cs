using System.Collections.Concurrent;

namespace backend.Auth;

public class TokenStore
{
    private readonly ConcurrentDictionary<string, int> _tokens = new();

    public string Create(int userId)
    {
        var token = Guid.NewGuid().ToString("N");
        _tokens[token] = userId;
        return token;
    }

    public int? GetUserId(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        return _tokens.TryGetValue(token, out var id) ? id : null;
    }
}