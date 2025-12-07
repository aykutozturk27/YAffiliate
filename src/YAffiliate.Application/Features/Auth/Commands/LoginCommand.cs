using MediatR;
using YAffiliate.Application.Features.Auth.Dtos;

namespace YAffiliate.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password, string CaptchaToken, string IpAddress) : IRequest<UserDashboardDto>;
