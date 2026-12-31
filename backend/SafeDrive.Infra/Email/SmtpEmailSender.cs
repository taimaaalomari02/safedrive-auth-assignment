using Microsoft.Extensions.Options;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Service;

namespace SafeDrive.Infra.Email;

public class SmtpEmailSender(IOptions<SmtpSettings> options) : IEmailSender
{
    public async Task SendAsync(string toEmail, string subject, string body)
    {
        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var filePath = Path.Combine(desktopPath, "SafeDrive_Reset_Email.html");

        var htmlContent = $"""
            <!DOCTYPE html>
            <html>
            <head><meta charset="utf-8"><title>{subject}</title></head>
            <body style="font-family: Segoe UI, sans-serif; padding: 24px; background: #f4f7fb;">
              <div style="max-width: 520px; margin: auto; background: #fff; padding: 24px; border-radius: 12px; border: 1px solid #dce6f2;">
                <p style="color: #64748b; font-size: 13px;"><strong>To:</strong> {toEmail}<br><strong>Subject:</strong> {subject}</p>
                <hr style="border: none; border-top: 1px solid #e2e8f0;">
                {body}
              </div>
            </body>
            </html>
            """;

        await File.WriteAllTextAsync(filePath, htmlContent);
        Console.WriteLine($"[EMAIL SAVED]: {filePath}");
    }
}
