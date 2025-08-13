using FluentValidation;
using User.Constants;
using User.Models.DTOs;

namespace User.Validations
{
    public class UserRegisterDtoValidator: AbstractValidator<UserRegisterDto>
    {
        public UserRegisterDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(Messages.InvalidEmail)
                .EmailAddress().WithMessage(Messages.InvalidEmail);

            RuleFor(x => x.PasswordHash)
                                .NotEmpty().WithMessage(Messages.InvalidPassword)
                .MinimumLength(8).WithMessage(Messages.InvalidPassword)
                .Matches("[A-Za-z]").WithMessage(Messages.InvalidPassword) 
                .Matches("[0-9]").WithMessage(Messages.InvalidPassword)    
                .Matches("[^a-zA-Z0-9]").WithMessage(Messages.InvalidPassword); 
        }
    }
}
