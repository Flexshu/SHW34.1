using System.Text.RegularExpressions;

namespace Server.Utils;

public static class Validator
{
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static (bool IsValid, string Error) ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email cannot be empty.");
        if (!EmailRegex.IsMatch(email))
            return (false, "Invalid email format.");
        return (true, string.Empty);
    }

    public static (bool IsValid, string Error) ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username cannot be empty.");
        if (username.Length < 3)
            return (false, "Username must be at least 3 characters long.");
        if (username.Length > 32)
            return (false, "Username cannot exceed 32 characters.");
        if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
            return (false, "Username may only contain letters, digits, and underscores.");
        return (true, string.Empty);
    }

    public static (bool IsValid, string Error) ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password cannot be empty.");
        if (password.Length < 8)
            return (false, "Password must be at least 8 characters long.");
        if (!password.Any(char.IsUpper))
            return (false, "Password must contain at least one uppercase letter.");
        if (!password.Any(char.IsDigit))
            return (false, "Password must contain at least one digit.");
        return (true, string.Empty);
    }
}