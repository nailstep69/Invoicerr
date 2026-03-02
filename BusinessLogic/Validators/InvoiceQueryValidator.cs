using FluentValidation;
using DataAccess.Entities;

namespace BusinessLogic.Validators;

public class InvoiceQueryValidator : AbstractValidator<InvoiceQueryParameters>
{
    public InvoiceQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}