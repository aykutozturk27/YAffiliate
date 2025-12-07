using YAffiliate.Application.Features.Auth.Commands;

namespace YAffiliate.Application.Abstractions.Notifications;

public interface IEmailService
{
    Task SendEmailAsync(RegisterUserCommand userCommand, string to, string subject, string body, CancellationToken ct = default);
}
