using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using YAffiliate.Application.Abstractions.Notifications;
using YAffiliate.Application.Features.Auth.Commands;

namespace YAffiliate.Infrastructure.Notifications;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(RegisterUserCommand userCommand, string to, string subject, string body, CancellationToken ct = default)
    {
        var emailSettings = _config.GetSection("EmailSettings");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(userCommand.Email, userCommand.Password));
        message.To.Add(new MailboxAddress("", to));

        message.Subject = subject;

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = body
        };

        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();

        try
        {
            await client.ConnectAsync(
                emailSettings["SmtpServer"],
                int.Parse(emailSettings["SmtpPort"]!),
                bool.Parse(emailSettings["EnableSsl"]!),
                ct
            );

            await client.AuthenticateAsync(
                emailSettings["Username"],
                emailSettings["Password"]
            );

            await client.SendAsync(message, ct);
        }
        finally
        {
            await client.DisconnectAsync(true, ct);
        }
    }
}
