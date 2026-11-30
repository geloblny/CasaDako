using CasaDako.Database;
using CasaDako.Models;

namespace CasaDako.Services;

public static class AuthService
{
    /// <summary>Returns the admin if credentials are valid (BCrypt hash check), otherwise null.</summary>
    public static Admin Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return null;
        string u = username.Trim().ToLower();
        var admin = MongoContext.Instance.Admins.First(a => a.Username == u);
        if (admin == null) return null;
        try { return BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash) ? admin : null; }
        catch { return null; }
    }
}
