namespace YAffiliate.Domain.Concrete.Common;

public class FailedInfo
{
    /// <summary>
    /// Bu IP için toplam başarısız giriş sayısı.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Bu IP üzerinden en son yapılan giriş denemesinin zamanı.
    /// </summary>
    public DateTime LastAttempt { get; set; }

    /// <summary>
    /// IP adresinin kilitli olduğu zaman aralığının bitiş tarihi.
    /// Kilit yoksa null’dır.
    /// </summary>
    public DateTime? LockedUntil { get; set; }
}
