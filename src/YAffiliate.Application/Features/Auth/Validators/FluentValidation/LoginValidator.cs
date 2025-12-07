using FluentValidation;
using YAffiliate.Application.Features.Auth.Commands;

namespace YAffiliate.Application.Features.Auth.Validatiors.FluentValidation
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email Is Required.")
                .EmailAddress().WithMessage("Invalid Email Format.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password Is Required.");

            RuleFor(x => x.CaptchaToken)
                .NotEmpty().WithMessage("Captcha Token Is Required.");
        }
    }
}
