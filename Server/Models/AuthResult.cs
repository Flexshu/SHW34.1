namespace Server.Models;

public class AuthResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public User? User { get; set; }

    public static AuthResult Ok(string message, User? user = null) =>
        new() { Success = true, Message = message, User = user };

    public static AuthResult Fail(string message) =>
        new() { Success = false, Message = message };
}