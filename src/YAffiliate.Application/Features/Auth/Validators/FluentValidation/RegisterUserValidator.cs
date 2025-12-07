using FluentValidation;
using YAffiliate.Application.Features.Auth.Commands;

namespace YAffiliate.Application.Features.Auth.Validatiors.FluentValidation
{
    public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email Is Required.")
                .EmailAddress().WithMessage("Invalid Email Format.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password Is Required.")
                .MinimumLength(8).WithMessage("Password Must Be At Least 8 Characters Long.")
                .Matches("[A-Z]").WithMessage("Password Must Contain At Least One Uppercase Letter.")
                .Matches("[a-z]").WithMessage("Password Must Contain At Least One Lowercase Letter.")
                .Matches("[0-9]").WithMessage("Password Must Contain At Least One Digit.")
                .Matches("[^a-zA-Z0-9]").WithMessage("Password Must Contain At Least One Special Character.");

            RuleFor(x => x.CaptchaToken)
                .NotEmpty().WithMessage("Captcha Token Is Required.");
        }
    }
}
