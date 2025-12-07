namespace YAffiliate.Application.Abstractions.Security
{
    public interface ILoginProtectionService
    {
        Task EnsureNotThrottledAsync(string ipAddress, CancellationToken ct);
        Task EnsureIpNotLockedAsync(string ipAddress, CancellationToken ct);
        Task RegisterFailedAttemptAsync(string ipAddress, string? email, CancellationToken ct);
        Task ResetFailedAttemptsAsync(string ipAddress, string? email, CancellationToken ct);
    }
}
