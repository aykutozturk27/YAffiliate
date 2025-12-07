using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Infrastructure.Persistence;
using YAffiliate.Infrastructure.Security;

namespace YAffiliate.Infrastructure.Registrations
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Add infrastructure services to the DI container
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext – SQL Server
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            // Repository & UoW
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Security services
            services.AddSingleton<ILoginProtectionService, InMemoryLoginProtectionService>();
            services.AddScoped<IReferralProtectionService, InMemoryReferralProtectionService>();

            // PasswordHasher implementasyonu
            services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();

            services.AddHttpClient();

            // Captcha Validator implementasyonu - Dummy (gerçek bir captcha servisi entegre edilebilir) -
            // Sistemde Google ReCaptcha kullanılacaksa bu kısmı değiştirilecek
            services.AddScoped<ICaptchaValidator, GoogleRecaptchaValidator>();

            return services;
        }
    }
}
