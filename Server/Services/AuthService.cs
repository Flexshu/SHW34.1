using Server.Models;
using Server.Utils;

namespace Server.Services;

public class AuthService
{
    private readonly UserRepository _repo;
    private readonly EmailService _emailService;

    public AuthService(UserRepository repo, EmailService emailService)
    {
        _repo = repo;
        _emailService = emailService;
    }

    public async Task<AuthResult> RegisterAsync(string username, string email, string password)
    {
        var (usernameOk, usernameErr) = Validator.ValidateUsername(username);
        if (!usernameOk) return AuthResult.Fail(usernameErr);

        var (emailOk, emailErr) = Validator.ValidateEmail(email);
        if (!emailOk) return AuthResult.Fail(emailErr);

        var (passOk, passErr) = Validator.ValidatePassword(password);
        if (!passOk) return AuthResult.Fail(passErr);

        if (_repo.FindByEmail(email) is not null)
            return AuthResult.Fail("A user with this email already exists.");

        if (_repo.FindByUsername(username) is not null)
            return AuthResult.Fail("This username is already taken.");

        string token = GenerateConfirmationToken();

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = PasswordHasher.Hash(password),
            EmailConfirmationToken = token,
            IsEmailConfirmed = false
        };

        _repo.Add(user);

        try
        {
            await _emailService.SendConfirmationEmailAsync(email, username, token);
        }
        catch (Exception ex)
        {
            _repo.Remove(user);
            return AuthResult.Fail($"Failed to send confirmation email: {ex.Message}");
        }

        return AuthResult.Ok(
            $"Registration successful! Check '{email}' and enter the confirmation code.",
            user
        );
    }

    public AuthResult ConfirmEmail(string email, string token)
    {
        var user = _repo.FindByEmailAndToken(email, token);

        if (user is null)
            return AuthResult.Fail("Invalid email or confirmation code.");

        if (user.IsEmailConfirmed)
            return AuthResult.Fail("This email has already been confirmed.");

        user.IsEmailConfirmed = true;
        user.EmailConfirmationToken = null;
        _repo.Update(user);

        return AuthResult.Ok("Email confirmed successfully! You can now log in.", user);
    }

    public AuthResult Login(string emailOrUsername, string password)
    {
        var user = _repo.FindByEmail(emailOrUsername)
                   ?? _repo.FindByUsername(emailOrUsername);

        if (user is null)
            return AuthResult.Fail("User not found.");

        if (!PasswordHasher.Verify(password, user.PasswordHash))
            return AuthResult.Fail("Incorrect password.");

        if (!user.IsEmailConfirmed)
            return AuthResult.Fail("Email not confirmed. Please check your inbox.");

        user.LastLoginAt = DateTime.UtcNow;
        _repo.Update(user);

        return AuthResult.Ok($"Welcome back, {user.Username}!", user);
    }

    private static string GenerateConfirmationToken()
    {
        var rng = new Random();
        return rng.Next(100_000, 999_999).ToString();
    }
}