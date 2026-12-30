using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Service;

namespace SafeDrive.Infra.Email;

public class SmtpEmailSender(IOptions<SmtpSettings> options) : IEmailSender
{
    public async Task SendAsync(string toEmail, string subject, string body)
    {
        var settings = options.Value;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.FromName, settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        client.Timeout = 10000; // 10 seconds
        await client.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.Auto);

        if (!string.IsNullOrWhiteSpace(settings.Username))
            await client.AuthenticateAsync(settings.Username, settings.Password);

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}