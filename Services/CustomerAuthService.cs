using System.Text.RegularExpressions;
using CasaDako.Database;
using CasaDako.Models;

namespace CasaDako.Services;

/// <summary>Customer accounts (register / log in). Passwords are stored as BCrypt hashes, never as plain text.</summary>
public static class CustomerAuthService
{
    /// <summary>The customer who is logged in right now (null = guest).</summary>
    public static Customer Current { get; private set; }
    public static void Logout() => Current = null;

    /// <summary>Returns an error message, or null when the account was created (and the customer is logged in).</summary>
    public static string Register(string name, string email, string phone, string password, string confirm)
    {
        name = (name ?? "").Trim(); email = (email ?? "").Trim().ToLowerInvariant(); phone = (phone ?? "").Trim();
        if (!Regex.IsMatch(name, @"^\p{L}+( \p{L}+)*$")) return "Full name must contain letters and spaces only.";
        if (email.Length > 60 || !Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase)) return "Please enter a valid Gmail address (up to 60 characters, e.g. juan@gmail.com).";
        if (!Regex.IsMatch(phone, @"^\+639\d{9}$")) return "Enter a valid mobile number: 10 digits starting with 9.";
        if ((password ?? "").Length < 6 || password.Length > 72) return "Password must be between 6 and 72 characters.";
        if (password != confirm) return "The two passwords do not match.";
        try
        {
            var db = MongoContext.Instance;
            var c = db.Customers.First(x => x.Email == email);
            if (c != null && !string.IsNullOrEmpty(c.PasswordHash)) return "This email already has an account. Please log in instead.";
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            if (c == null)
            {
                c = new Customer { FullName = name, Email = email, Phone = phone, PasswordHash = hash, MustChangePassword = false };
                db.Customers.Insert(c);
            }
            else   // this guest booked before without an account: attach the password to the same record so old bookings show up
            {
                c.FullName = name; c.Phone = phone; c.PasswordHash = hash;
                c.MustChangePassword = false;
                db.Customers.Update(c);
            }
            Current = c;
            return null;
        }
        catch (Exception ex) { return "Could not create the account: " + ex.Message; }
    }

    public static string ChangePassword(Customer customer, string password, string confirm)
    {
        if (customer == null) return "No customer account is loaded.";
        if (string.IsNullOrEmpty(password) || password.Length < 6 || password.Length > 72) return "Password must be between 6 and 72 characters.";
        if (password != confirm) return "The two passwords do not match.";
        try
        {
            customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            customer.MustChangePassword = false;
            MongoContext.Instance.Customers.Update(customer);
            Current = customer;
            return null;
        }
        catch (Exception ex) { return "Could not change your password: " + ex.Message; }
    }

    /// <summary>Returns an error message, or null when the login worked.</summary>
    public static string Login(string email, string password)
    {
        email = (email ?? "").Trim().ToLowerInvariant();
        if (email.Length > 60 || !Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase)) return "Enter a valid @gmail.com address (up to 60 characters).";
        if (string.IsNullOrEmpty(password)) return "Enter your email and password.";
        try
        {
            var c = MongoContext.Instance.Customers.First(x => x.Email == email);
            if (c == null) return "No account found for this email. Please register first.";
            if (string.IsNullOrEmpty(c.PasswordHash)) return "This email has no password yet. Please choose \"Create an account\" with the same email.";
            bool ok;
            try { ok = BCrypt.Net.BCrypt.Verify(password, c.PasswordHash); } catch { ok = false; }
            if (!ok) return "Wrong email or password.";
            Current = c;
            return null;
        }
        catch (Exception ex) { return "Could not log in: " + ex.Message; }
    }
}
