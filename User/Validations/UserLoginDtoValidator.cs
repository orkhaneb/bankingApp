using FluentValidation;
using User.Constants;
using User.Models.DTOs;

namespace User.Validations
{
    public class UserLoginDtoValidator : AbstractValidator<UserLoginDto>
    {
        public UserLoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(Messages.InvalidEmail)
                .EmailAddress().WithMessage(Messages.InvalidEmail);

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage(Messages.InvalidPassword);
        }
    }
}
