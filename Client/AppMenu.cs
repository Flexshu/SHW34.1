using Server.Models;
using Server.Services;
using Server.Utils;
using Client.Utils;

namespace Client;

public class AppMenu
{
    private readonly AuthService _auth;
    private User? _currentUser;

    public AppMenu(AuthService auth)
    {
        _auth = auth;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            ConsoleUI.PrintHeader("AUTH SYSTEM");

            if (_currentUser is not null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  Logged in as: {_currentUser.Username} ({_currentUser.Email})");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("  [1] Register");
            Console.WriteLine("  [2] Confirm email");
            Console.WriteLine("  [3] Log in");
            Console.WriteLine("  [4] Profile");
            Console.WriteLine("  [0] Exit");
            Console.WriteLine();

            string choice = ConsoleUI.ReadInput("  Your choice: ").Trim();

            switch (choice)
            {
                case "1": await RegisterFormAsync(); break;
                case "2": ConfirmEmailForm(); break;
                case "3": LoginForm(); break;
                case "4": ShowProfile(); break;
                case "0":
                    Console.Clear();
                    ConsoleUI.PrintInfo("Goodbye!");
                    return;
                default:
                    ConsoleUI.PrintError("Unknown command.");
                    ConsoleUI.Pause();
                    break;
            }
        }
    }

    private async Task RegisterFormAsync()
    {
        Console.Clear();
        ConsoleUI.PrintHeader("REGISTER");

        string username = ConsoleUI.ReadInput("  Username: ");
        string email    = ConsoleUI.ReadInput("  Email: ");
        string password = ConsoleUI.ReadPassword("  Password: ");
        string confirm  = ConsoleUI.ReadPassword("  Confirm password: ");

        if (password != confirm)
        {
            ConsoleUI.PrintError("Passwords do not match.");
            ConsoleUI.Pause();
            return;
        }

        var result = await _auth.RegisterAsync(username, email, password);

        if (result.Success)
            ConsoleUI.PrintSuccess(result.Message);
        else
            ConsoleUI.PrintError(result.Message);

        ConsoleUI.Pause();
    }

    private void ConfirmEmailForm()
    {
        Console.Clear();
        ConsoleUI.PrintHeader("CONFIRM EMAIL");

        string email = ConsoleUI.ReadInput("  Email: ");
        string token = ConsoleUI.ReadInput("  Confirmation code: ");

        var result = _auth.ConfirmEmail(email, token);

        if (result.Success)
            ConsoleUI.PrintSuccess(result.Message);
        else
            ConsoleUI.PrintError(result.Message);

        ConsoleUI.Pause();
    }

    private void LoginForm()
    {
        Console.Clear();
        ConsoleUI.PrintHeader("LOG IN");

        ConsoleUI.PrintDim("  (you can use email or username)");
        string login    = ConsoleUI.ReadInput("  Email / Username: ");
        string password = ConsoleUI.ReadPassword("  Password: ");

        var result = _auth.Login(login, password);

        if (result.Success)
        {
            _currentUser = result.User;
            ConsoleUI.PrintSuccess(result.Message);
        }
        else
        {
            ConsoleUI.PrintError(result.Message);
        }

        ConsoleUI.Pause();
    }

    private void ShowProfile()
    {
        Console.Clear();
        ConsoleUI.PrintHeader("PROFILE");

        if (_currentUser is null)
        {
            ConsoleUI.PrintError("You are not logged in.");
            ConsoleUI.Pause();
            return;
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"  ID:             {_currentUser.Id}");
        Console.WriteLine($"  Username:       {_currentUser.Username}");
        Console.WriteLine($"  Email:          {_currentUser.Email}");
        Console.WriteLine($"  Confirmed:      {(_currentUser.IsEmailConfirmed ? "✓ Yes" : "✗ No")}");
        Console.WriteLine($"  Registered at:  {_currentUser.CreatedAt:dd.MM.yyyy HH:mm}");
        if (_currentUser.LastLoginAt.HasValue)
            Console.WriteLine($"  Last login:     {_currentUser.LastLoginAt:dd.MM.yyyy HH:mm}");
        Console.ResetColor();

        Console.WriteLine();
        string input = ConsoleUI.ReadInput("  [L] Log out, or Enter to go back: ");
        if (input.Trim().Equals("L", StringComparison.OrdinalIgnoreCase))
        {
            _currentUser = null;
            ConsoleUI.PrintSuccess("You have been logged out.");
            ConsoleUI.Pause();
        }
    }
}