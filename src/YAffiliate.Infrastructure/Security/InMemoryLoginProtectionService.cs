using System.Collections.Concurrent;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Domain.Concrete.Common;

namespace YAffiliate.Infrastructure.Security
{
    /// <summary>
    /// IP adresi bazlı giriş denemelerini takip eden,
    /// çok sık istek atmayı engelleyen (throttling),
    /// arka arkaya 10 başarısız girişte IP kilitleyen
    /// basit bir bellek içi (InMemory) koruma servisidir.
    /// </summary>
    public class InMemoryLoginProtectionService : ILoginProtectionService
    {
        /// <summary>
        /// Her IP için başarısız giriş denemelerini bellekte tutan thread-safe sözlük.
        /// </summary>
        private readonly ConcurrentDictionary<string, FailedInfo> _failedByIp = new();

        /// <summary>
        /// Çok sık istek yapılmasını engelleyen zaman penceresi.
        /// Örneğin: 2 saniye içinde birden fazla giriş denemesini yasaklar.
        /// </summary>
        private readonly TimeSpan _throttleWindow = TimeSpan.FromSeconds(2);

        /// <summary>
        /// 10 başarısız girişten sonra IP'nin ne kadar süre kilitleneceği.
        /// Örneğin: 15 dakika.
        /// </summary>
        private readonly TimeSpan _lockDuration = TimeSpan.FromMinutes(15);

        /// <summary>
        /// IP adresinin çok sık istek yapıp yapmadığını kontrol eder.
        /// throttleWindow süresi dolmadan tekrar giriş denemesi yapılırsa hata fırlatır.
        /// </summary>
        /// <param name="ipAddress">Kullanıcının IP adresi.</param>
        /// <param name="ct">İptal tokeni.</param>
        public Task EnsureNotThrottledAsync(string ipAddress, CancellationToken ct)
        {
            if (_failedByIp.TryGetValue(ipAddress, out var info))
            {
                if (DateTime.UtcNow - info.LastAttempt < _throttleWindow)
                    throw new InvalidOperationException("Too many requests. Please try again.");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// IP adresinin kilitli olup olmadığını kontrol eder.
        /// LockedUntil gelecekte bir tarih ise IP halen kilitlidir.
        /// </summary>
        /// <param name="ipAddress">Kullanıcının IP adresi.</param>
        /// <param name="ct">İptal tokeni.</param>
        public Task EnsureIpNotLockedAsync(string ipAddress, CancellationToken ct)
        {
            if (_failedByIp.TryGetValue(ipAddress, out var info))
            {
                if (info.LockedUntil.HasValue && info.LockedUntil.Value > DateTime.UtcNow)
                    throw new InvalidOperationException("IP locked due to many failed attempts.");
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// Bir başarısız giriş denemesi kaydeder.
        /// Aynı IP için sayaç 10’a ulaşırsa IP belirlenen süre kadar kilitlenir.
        /// </summary>
        /// <param name="ipAddress">Kullanıcının IP adresi.</param>
        /// <param name="email">Hatalı giriş yapılan e-posta (opsiyonel).</param>
        /// <param name="ct">İptal tokeni.</param>
        public Task RegisterFailedAttemptAsync(string ipAddress, string? email, CancellationToken ct)
        {
            var info = _failedByIp.GetOrAdd(ipAddress, _ => new FailedInfo());
            info.Count++;
            info.LastAttempt = DateTime.UtcNow;

            // 10 ardışık hatalı giriş olursa IP kilitlenir.
            if (info.Count >= 10)
            {
                info.LockedUntil = DateTime.UtcNow.Add(_lockDuration);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Giriş başarılı olduğunda bu IP için başarısız giriş sayaçlarını sıfırlar.
        /// IP sözlükten tamamen silinir.
        /// </summary>
        /// <param name="ipAddress">Kullanıcının IP adresi.</param>
        /// <param name="email">Başarılı giriş yapan kullanıcının e-postası (opsiyonel).</param>
        /// <param name="ct">İptal tokeni.</param>
        public Task ResetFailedAttemptsAsync(string ipAddress, string? email, CancellationToken ct)
        {
            _failedByIp.TryRemove(ipAddress, out _);
            return Task.CompletedTask;
        }
    }
}
