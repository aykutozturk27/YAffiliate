using YAffiliate.Domain.Concrete.Common;

namespace YAffiliate.Domain.Concrete.Security;

public class LoginAttempt : BaseEntity
{
    public string IpAddress { get; private set; } = default!;
    public string? Email { get; private set; }
    public bool IsSuccessful { get; private set; }

    private LoginAttempt() { }

    public static LoginAttempt Create(string ip, string? email, bool success)
        => new LoginAttempt
        {
            IpAddress = ip,
            Email = email,
            IsSuccessful = success
        };
}
