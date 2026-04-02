using Client;
using Server.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var repo = new UserRepository();
var emailService = new EmailService();
var authService = new AuthService(repo, emailService);
var menu = new AppMenu(authService);

await menu.RunAsync();