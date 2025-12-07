namespace YAffiliate.Application.Common;

public static class CaptchaRateLimitStore
{
    private static readonly Dictionary<string, (int Count, DateTime LastAttempt)> _store
        = new Dictionary<string, (int, DateTime)>();

    private static readonly object _lock = new();

    private const int MaxAttempts = 5;
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(20);

    public static void Register(string ip)
    {
        lock (_lock)
        {
            if (!_store.ContainsKey(ip))
            {
                _store[ip] = (1, DateTime.UtcNow);
                return;
            }

            var (count, last) = _store[ip];

            // window dışına çıkıldıysa reset
            if (DateTime.UtcNow - last > Window)
            {
                _store[ip] = (1, DateTime.UtcNow);
                return;
            }

            // window içindeyse incremento
            _store[ip] = (count + 1, DateTime.UtcNow);
        }
    }

    public static bool IsBlocked(string ip)
    {
        lock (_lock)
        {
            if (!_store.ContainsKey(ip))
                return false;

            var (count, last) = _store[ip];

            if (count >= MaxAttempts && DateTime.UtcNow - last <= Window)
                return true;

            return false;
        }
    }
}
