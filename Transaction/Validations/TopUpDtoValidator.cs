using FluentValidation;
using Transaction.Constants;
using Transaction.Models.DTOs;

namespace Transaction.Validations
{
    public class TopUpDtoValidator : AbstractValidator<TopUpDto>
    {
        public TopUpDtoValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage(Messages.AmountInvalid);
        }
    }
}
