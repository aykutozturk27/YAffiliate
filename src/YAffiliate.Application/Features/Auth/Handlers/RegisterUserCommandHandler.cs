using MediatR;
using YAffiliate.Application.Abstractions.Persistence;
using YAffiliate.Application.Abstractions.Security;
using YAffiliate.Application.Common;
using YAffiliate.Application.Features.Auth.Commands;
using YAffiliate.Domain.Concrete.Referrals;
using YAffiliate.Domain.Concrete.Users;
using YAffiliate.Domain.Constants;

namespace YAffiliate.Application.Features.Auth.Handlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, int>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<ReferralLink> _referralRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly IReferralProtectionService _referralProtectionService;
        private readonly ICaptchaValidator _captchaValidator;

        public RegisterUserCommandHandler(
            IRepository<User> userRepository,
            IRepository<ReferralLink> referralRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork uow,
            IReferralProtectionService referralProtectionService,
            ICaptchaValidator captchaValidator)
        {
            _userRepository = userRepository;
            _referralRepository = referralRepository;
            _passwordHasher = passwordHasher;
            _uow = uow;
            _referralProtectionService = referralProtectionService;
            _captchaValidator = captchaValidator;
        }

        public async Task<int> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
        {
            // 1) XSS koruması
            var email = InputSanitizer.Sanitize(command.Email);

            // 2) madde: Captcha robot koruması
            var captchaOk = await _captchaValidator.ValidateAsync(command.CaptchaToken, command.IpAddress, cancellationToken);
            if (!captchaOk)
                throw new InvalidOperationException("Invalid captcha.");

            // 3) email kayıtlı mı?
            var existing = await _userRepository.FirstOrDefaultAsync(u => u.Email == email, ct: cancellationToken);
            if (existing != null)
                throw new InvalidOperationException("Email already registered.");

            // 4) şifre hash
            var (hash, salt) = _passwordHasher.HashPassword(command.Password);

            User newUser;

            // 5) Referral yoksa → Customer kayıt
            if (string.IsNullOrWhiteSpace(command.ReferralCode))
            {
                newUser = User.CreateCustomer(email, hash, salt, RoleNames.Customer.ToString());
                await _userRepository.AddAsync(newUser, ct: cancellationToken);
            }
            else
            {
                // 6) Referral brute force koruması
                await _referralProtectionService.CheckOrThrowAsync(command.ReferralCode!, command.IpAddress, ct: cancellationToken);

                // 7) referral valid mi?
                var referral = await _referralRepository.FirstOrDefaultAsync(
                    r => r.Code == command.ReferralCode && r.IsActive, ct: cancellationToken);

                if (referral is null || !referral.CanBeUsed())
                    throw new InvalidOperationException("Invalid referral code.");

                // 8) Manager kayıt
                newUser = User.CreateManager(email, hash, salt, referral.Code, referral.ManagerUserId, RoleNames.Manager.ToString());
                await _userRepository.AddAsync(newUser, ct: cancellationToken);

                // 9) Referral kullanımını güncelle
                referral.IncrementUsage();
            }

            // 10) DB Save
            await _uow.SaveChangesAsync(ct: cancellationToken);

            return newUser.Id;
        }
    }
}
