using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Domain.Concrete.Referrals;

namespace YAffiliate.Infrastructure.Seed;

public static class ReferralLinkSeeder
{
    private const string ReferralCode = "MANAGER123";
    private const int MaxUsage = 100;

    public static async Task SeedAsync(
        int adminUserId,
        IRepository<ReferralLink> referralRepository,
        IUnitOfWork uow)
    {
        // Kod zaten varsa atla
        var exists = await referralRepository.FirstOrDefaultAsync(r => r.Code == ReferralCode);
        if (exists != null)
            return;

        var referral = ReferralLink.Create(
            managerUserId: adminUserId,
            code: ReferralCode,
            maxUsage: MaxUsage
        );

        await referralRepository.AddAsync(referral);
        await uow.SaveChangesAsync();
    }
}
