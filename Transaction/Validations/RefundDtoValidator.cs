using FluentValidation;
using Transaction.Constants;
using Transaction.Models.DTOs;

namespace Transaction.Validations
{
    public class RefundDtoValidator : AbstractValidator<RefundDto>
    {
        public RefundDtoValidator()
        {
            RuleFor(x => x.PurchaseId)
                .GreaterThan(0).WithMessage(Messages.PurchaseIdInvalid);

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage(Messages.AmountInvalid);
        }
    }
}
