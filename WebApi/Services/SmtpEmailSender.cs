using Application.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace WebAPI.Services;

public class SmtpEmailSender(IConfiguration config) : IEmailSender
{
    private readonly IConfiguration _config = config;

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var host = _config["Smtp:Host"]
            ?? throw new InvalidOperationException("Configure Smtp:Host.");
        var port = int.Parse(
            _config["Smtp:Port"]
            ?? throw new InvalidOperationException("Configure Smtp:Port."));
        var username = _config["Smtp:Username"]
            ?? throw new InvalidOperationException("Configure Smtp:Username.");
        var password = _config["Smtp:Password"]
            ?? throw new InvalidOperationException("Configure Smtp:Password.");
        var from = _config["Smtp:From"]
            ?? throw new InvalidOperationException("Configure Smtp:From.");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(
            host,
            port,
            SecureSocketOptions.SslOnConnect);
        await client.AuthenticateAsync(username, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
