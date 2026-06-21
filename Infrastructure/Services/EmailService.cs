using System.Net;
using System.Net.Mail;
using Application.DTOs.Settings;
using Application.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(EmailMessageDto message)
    {
        using var smtpClient = new SmtpClient(_settings.SmtpServer, _settings.Port);
        smtpClient.Credentials = new NetworkCredential(_settings.Email, _settings.Password);
        smtpClient.EnableSsl = true;

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_settings.Email, "Online Courses"),
            Subject = message.Subject,
            Body = message.Body,
            IsBodyHtml = message.IsHtml
        };

        mailMessage.To.Add(message.To);

        await smtpClient.SendMailAsync(mailMessage);
    }
}