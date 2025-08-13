using Customer.Models.DTOs;
using Customer.Constants;
using FluentValidation;

namespace Customer.Validations
{
    public class CustomerUpdateDtoValidator : AbstractValidator<CustomerUpdateDto>
    {
        public CustomerUpdateDtoValidator()
        {
            RuleFor(x => x.Name)
                           .NotEmpty().WithMessage(Messages.NameRequired)
                           .Matches("^[a-zA-ZƏəĞğİıÖöŞşÜüÇç]+$").WithMessage(Messages.NameLettersOnly);

            RuleFor(x => x.Surname)
                .NotEmpty().WithMessage(Messages.SurnameRequired)
                .Matches("^[a-zA-ZƏəĞğİıÖöŞşÜüÇç]+$").WithMessage(Messages.SurnameLettersOnly);

            RuleFor(x => x.BirthDate)
                .NotEmpty().WithMessage(Messages.BirthDateRequired)
                .Must(d => d <= DateTime.UtcNow.AddYears(-18)).WithMessage(Messages.MustBe18Plus);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage(Messages.PhoneRequired)
                .Matches(@"^\+994\d{9}$").WithMessage(Messages.PhoneFormatAz);
        }

        private bool BeAtLeast18(DateTime birthDate)
        {
            return birthDate <= DateTime.UtcNow.AddYears(-18);
        }
    }
}
