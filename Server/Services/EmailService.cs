using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Server.Services;

public class EmailService
{
    private const string SenderEmail = "yehork2009@gmail.com";
    private const string SenderName  = "AuthSystem";
    private const string AppPassword  = "fdbw sixv cfic emxh";
    private const string SmtpHost    = "smtp.gmail.com";
    private const int    SmtpPort    = 587;

    public async Task SendConfirmationEmailAsync(string email, string username, string token)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(SenderName, SenderEmail));
        message.To.Add(new MailboxAddress(username, email));
        message.Subject = "Email Address Confirmation";

        message.Body = new TextPart("plain")
        {
            Text = $"Hello, {username}!\n\n" +
                   $"Your confirmation code: {token}\n\n" +
                   $"Enter this code in the application to activate your account."
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(SenderEmail, AppPassword);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}