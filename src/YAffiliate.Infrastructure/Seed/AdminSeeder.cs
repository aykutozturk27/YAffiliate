using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Domain.Concrete.Users;

namespace YAffiliate.Infrastructure.Seed
{
    public static class AdminSeeder
    {
        private const string AdminEmail = "admin@test.com";
        private const string AdminPassword = "Admin123!";
        private const string AdminRoleName = "Admin";

        public static async Task<int> SeedAsync(
            IRepository<User> userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork uow)
        {
            // Bu email ile bir admin var mı?
            var existing = await userRepository.FirstOrDefaultAsync(u => u.Email == AdminEmail);

            if (existing != null)
                return existing.Id; // Admin ID'sini döner

            // Şifre hash
            var (hash, salt) = passwordHasher.HashPassword(AdminPassword);

            // Yeni admin oluştur
            var admin = User.CreateAdmin(
                email: AdminEmail,
                hash: hash,
                salt: salt,
                roleName: AdminRoleName
            );

            await userRepository.AddAsync(admin);
            await uow.SaveChangesAsync();

            return admin.Id;
        }
    }
}
