using YAffiliate.Domain.Concrete.Common;

namespace YAffiliate.Domain.Concrete.Referrals;

public class ReferralLink : BaseEntity
{
    public string Code { get; private set; } = default!;
    public int ManagerUserId { get; private set; }
    public bool IsActive { get; private set; }
    public int MaxUsageCount { get; private set; } = 100;
    public int UsedCount { get; private set; } = 0;

    private ReferralLink() { }

    public static ReferralLink Create(int managerUserId, string code, int maxUsage = 100)
        => new ReferralLink
        {
            ManagerUserId = managerUserId,
            Code = code,
            MaxUsageCount = maxUsage,
            UsedCount = 0,
            IsActive = true
        };

    public bool CanBeUsed() => IsActive && UsedCount < MaxUsageCount;

    public void IncrementUsage()
    {
        UsedCount++;

        if (UsedCount >= MaxUsageCount)
            IsActive = false;
    }
}
