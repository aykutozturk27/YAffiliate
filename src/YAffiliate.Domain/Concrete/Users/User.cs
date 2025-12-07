using YAffiliate.Domain.Concrete.Common;

namespace YAffiliate.Domain.Concrete.Users;

public class User : BaseEntity
{
    private User() { }

    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string PasswordSalt { get; private set; } = default!;

    // Role
    public string RoleName { get; set; }

    public bool IsLocked { get; private set; }
    public DateTime? LockoutEnd { get; private set; }

    public string? ReferralCode { get; private set; }
    public int? ReferredByUserId { get; private set; }


    // ⭐ FACTORY: CUSTOMER
    public static User CreateCustomer(
        string email,
        string passwordHash,
        string salt,
        string customerRoleName)
        => new User
        {
            Email = email,
            PasswordHash = passwordHash,
            PasswordSalt = salt,
            RoleName = customerRoleName
        };

    // ⭐ FACTORY: MANAGER
    public static User CreateManager(
        string email,
        string passwordHash,
        string salt,
        string referralCode,
        int? referredByUserId,
        string managerRoleName)
        => new User
        {
            Email = email,
            PasswordHash = passwordHash,
            PasswordSalt = salt,
            RoleName = managerRoleName,
            ReferralCode = referralCode,
            ReferredByUserId = referredByUserId
        };

    // ⭐ FACTORY: ADMİN
    public static User CreateAdmin(string email, string hash, string salt, string roleName)
    => new User
    {
        Email = email,
        PasswordHash = hash,
        PasswordSalt = salt,
        RoleName = roleName
    };

    // 🔐 Lock / Unlock
    public void Lock(TimeSpan duration)
    {
        IsLocked = true;
        LockoutEnd = DateTime.UtcNow.Add(duration);
    }

    public void Unlock()
    {
        IsLocked = false;
        LockoutEnd = null;
    }
}
