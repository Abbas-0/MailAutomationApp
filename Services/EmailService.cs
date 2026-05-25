using System.Net;
using System.Net.Mail;
using MailAutomationApp.Models;

namespace MailAutomationApp.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmail(EmailRequest request)
    {
        var smtpServer =
            _configuration["EmailSettings:SmtpServer"];

        var portString =
            _configuration["EmailSettings:Port"];

        var senderEmail =
            _configuration["EmailSettings:SenderEmail"];

        var password =
            _configuration["EmailSettings:Password"];

        if (string.IsNullOrWhiteSpace(smtpServer) ||
            string.IsNullOrWhiteSpace(portString) ||
            string.IsNullOrWhiteSpace(senderEmail) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Email config missing");
        }

        int port = int.Parse(portString);

        using var client = new SmtpClient(smtpServer)
        {
            Port = port,
            EnableSsl = true,
            Credentials = new NetworkCredential(
                senderEmail,
                password)
        };

        foreach (var recipient in request.Recipients)
        {
            if (string.IsNullOrWhiteSpace(recipient))
            {
                continue;
            }

            var mail = new MailMessage
            {
                From = new MailAddress(senderEmail),
                Subject = request.Subject,
                Body = request.Body,
                IsBodyHtml = true
            };

            mail.To.Add(recipient.Trim());

            await client.SendMailAsync(mail);
        }
    }
}