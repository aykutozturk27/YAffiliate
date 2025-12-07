using Microsoft.Extensions.DependencyInjection;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Domain.Concrete.Referrals;
using YAffiliate.Domain.Concrete.Users;

namespace YAffiliate.Infrastructure.Seed
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var userRepo = scope.ServiceProvider.GetRequiredService<IRepository<User>>();
            var referralRepo = scope.ServiceProvider.GetRequiredService<IRepository<ReferralLink>>();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            // 1) Admin yoksa oluştur
            int adminId = await AdminSeeder.SeedAsync(userRepo, passwordHasher, uow);

            // 2) Admin'e bağlı referral oluştur
            await ReferralLinkSeeder.SeedAsync(adminId, referralRepo, uow);
        }
    }

}
