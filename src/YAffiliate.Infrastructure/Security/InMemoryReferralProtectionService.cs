using System.Collections.Concurrent;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Domain.Concrete.Referrals;

namespace YAffiliate.Infrastructure.Security;

public class InMemoryReferralProtectionService : IReferralProtectionService
{
    private readonly IRepository<ReferralLink> _referralRepository;

    // ip:referral -> (hatalı deneme sayısı, block bitiş zamanı)
    private readonly ConcurrentDictionary<string, (int Count, DateTime? BlockUntil)> _attempts
        = new();

    private const int MaxInvalidAttempts = 5;
    private const int BlockMinutes = 10;

    public InMemoryReferralProtectionService(IRepository<ReferralLink> referralRepository)
    {
        _referralRepository = referralRepository;
    }

    public async Task CheckOrThrowAsync(string referralCode, string ip, CancellationToken ct = default)
    {
        var key = $"{ip}:{referralCode}";
        var entry = _attempts.GetOrAdd(key, _ => (0, null));

        // 1) Eğer blok devam ediyorsa erişim reddedilir
        if (entry.BlockUntil.HasValue && entry.BlockUntil.Value > DateTime.UtcNow)
            throw new InvalidOperationException("Referral code temporarily blocked.");

        // 2) Referral veri tabanında var mı?
        bool referralExists = await CheckReferralInDatabase(referralCode, ct);

        if (!referralExists)
        {
            // Hatalı deneme
            var newCount = entry.Count + 1;

            if (newCount >= MaxInvalidAttempts)
            {
                // Block uygula
                _attempts[key] = (newCount, DateTime.UtcNow.AddMinutes(BlockMinutes));
                throw new InvalidOperationException("Referral code temporarily blocked.");
            }

            // Sayaç güncelle
            _attempts[key] = (newCount, null);
            throw new InvalidOperationException("Invalid referral code.");
        }
        else
        {
            // Referral doğru → brute-force sayaç sıfırlanır
            _attempts[key] = (0, null);
        }
    }

    /// <summary>
    /// Referral kodunu gerçek DB üzerinden kontrol eder.
    /// </summary>
    private async Task<bool> CheckReferralInDatabase(string referralCode, CancellationToken ct)
    {
        var referral = await _referralRepository.FirstOrDefaultAsync(
            r => r.Code == referralCode && r.IsActive, ct: ct);

        return referral != null;
    }
}


