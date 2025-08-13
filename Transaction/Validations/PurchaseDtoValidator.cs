using FluentValidation;
using Transaction.Constants;
using Transaction.Models.DTOs;

namespace Transaction.Validations
{
    public class PurchaseDtoValidator : AbstractValidator<PurchaseDto>
    {
        public PurchaseDtoValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage(Messages.AmountInvalid);
        }
    }
}
