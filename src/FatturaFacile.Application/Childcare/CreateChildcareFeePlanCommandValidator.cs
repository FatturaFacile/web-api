// <copyright file="CreateChildcareFeePlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareFeePlanCommand"/>.</summary>
public sealed class CreateChildcareFeePlanCommandValidator : AbstractValidator<CreateChildcareFeePlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareFeePlanCommandValidator"/> class.</summary>
    public CreateChildcareFeePlanCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(x => x.Basis).NotEmpty()
            .Must(v => v is null || ChildcareVocabulary.FeeBases.Contains(v, StringComparer.Ordinal)).WithMessage("The selected basis is invalid.");
        _ = RuleFor(x => x.Amount).NotNull().GreaterThanOrEqualTo(0).Must(HasTwoDecimals).WithMessage("The amount may have at most two decimals.");
        _ = RuleFor(x => x.MealAmount).GreaterThanOrEqualTo(0).Must(HasTwoDecimals).WithMessage("The meal amount may have at most two decimals.");
        _ = RuleFor(x => x.TaxRate).NotNull().InclusiveBetween(0, 100).Must(HasTwoDecimals).WithMessage("The tax rate may have at most two decimals.");
        _ = RuleFor(x => x.Currency).NotEmpty().Length(3);
    }

    private static bool HasTwoDecimals(decimal? value) => value is not { } amount || decimal.Round(amount, 2, MidpointRounding.ToEven) == amount;
}
