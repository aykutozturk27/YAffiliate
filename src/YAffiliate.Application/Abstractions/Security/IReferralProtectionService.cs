namespace YAffiliate.Application.Abstractions.Security
{
    public interface IReferralProtectionService
    {
        Task CheckOrThrowAsync(string referralCode, string ip, CancellationToken ct);
    }
}
