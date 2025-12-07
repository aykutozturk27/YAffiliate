using MediatR;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Application.Common;
using YAffiliate.Application.Features.Auth.Commands;
using YAffiliate.Application.Features.Auth.Dtos;
using YAffiliate.Domain.Concrete.Security;
using YAffiliate.Domain.Concrete.Users;

namespace YAffiliate.Application.Features.Auth.Handlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, UserDashboardDto>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<LoginAttempt> _loginAttemptRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly ICaptchaValidator _captchaValidator;
        private readonly ILoginProtectionService _loginProtectionService;

        public LoginCommandHandler(
            IRepository<User> userRepository,
            IRepository<LoginAttempt> loginAttemptRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork uow,
            ICaptchaValidator captchaValidator,
            ILoginProtectionService loginProtectionService)
        {
            _userRepository = userRepository;
            _loginAttemptRepository = loginAttemptRepository;
            _passwordHasher = passwordHasher;
            _uow = uow;
            _captchaValidator = captchaValidator;
            _loginProtectionService = loginProtectionService;
        }

        public async Task<UserDashboardDto> Handle(LoginCommand command, CancellationToken ct)
        {
            var ip = command.IpAddress;

            // 1. madde: robot koruması
            var captchaOk = await _captchaValidator.ValidateAsync(command.CaptchaToken, ip, ct);
            if (!captchaOk)
                throw new InvalidOperationException("Invalid captcha.");

            // 2. madde: rate limit / throttling
            await _loginProtectionService.EnsureNotThrottledAsync(ip, ct);

            // 3. madde: 10 hatalı giriş sonrası IP blok
            await _loginProtectionService.EnsureIpNotLockedAsync(ip, ct);

            var email = InputSanitizer.Sanitize(command.Email); // basic XSS guard

            // kullanıcıyı role ile beraber çekiyoruz
            var user = await _userRepository.FirstOrDefaultAsync(
                u => u.Email == email,
                ct: ct);

            if (user == null)
            {
                await RecordAttempt(ip, email, false, ct);
                await _loginProtectionService.RegisterFailedAttemptAsync(ip, email, ct);
                throw new InvalidOperationException("Invalid credentials.");
            }

            if (user.IsLocked && user.LockoutEnd > DateTime.UtcNow)
                throw new InvalidOperationException("User is locked.");

            var success = _passwordHasher.Verify(command.Password, user.PasswordHash, user.PasswordSalt);

            if (!success)
            {
                await RecordAttempt(ip, email, false, ct);
                await _loginProtectionService.RegisterFailedAttemptAsync(ip, email, ct);
                throw new InvalidOperationException("Invalid credentials.");
            }

            // başarılı giriş
            await RecordAttempt(ip, email, true, ct);
            await _loginProtectionService.ResetFailedAttemptsAsync(ip, email, ct);

            await _uow.SaveChangesAsync(ct);

            return new UserDashboardDto(
                user.Id,
                user.Email,
                user.RoleName 
            );
        }

        private async Task RecordAttempt(string ip, string email, bool success, CancellationToken ct)
        {
            var attempt = LoginAttempt.Create(ip, email, success);
            await _loginAttemptRepository.AddAsync(attempt, ct);
        }
    }
}
