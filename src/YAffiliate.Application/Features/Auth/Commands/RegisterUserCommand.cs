using MediatR;

namespace YAffiliate.Application.Features.Auth.Commands;

public record RegisterUserCommand(string Email, string Password, string CaptchaToken, string? ReferralCode, string IpAddress) : IRequest<int>;
