// <copyright file="CreateTaxMatrixRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FluentValidation;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Validates <see cref="CreateTaxMatrixRuleCommand"/>.</summary>
public sealed class CreateTaxMatrixRuleCommandValidator : AbstractValidator<CreateTaxMatrixRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTaxMatrixRuleCommandValidator"/> class.</summary>
    public CreateTaxMatrixRuleCommandValidator()
    {
        _ = RuleFor(c => c.RuleCode).NotEmpty().MaximumLength(60);
        _ = RuleFor(c => c.SellerCountry).NotEmpty().Matches("^[A-Za-z]{2}$");
        _ = RuleFor(c => c.BuyerCountry).Matches("^[A-Za-z]{2}$").When(c => !string.IsNullOrEmpty(c.BuyerCountry));
        _ = RuleFor(c => c.BuyerCountryGroup).Must(v => MultiCountryBuyerGroups.All.Contains(v, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.BuyerCountryGroup)).WithMessage("The selected buyer country group is invalid.");
        OneOfOrAny(c => c.BuyerType, MultiCountryBuyerTypes.All, "The selected buyer type is invalid.");
        OneOfOrAny(c => c.VatValidationStatus, VatValidationStatuses.All, "The selected vat validation status is invalid.");
        OneOfOrAny(c => c.ProductCategory, MultiCountryProductCategories.All, "The selected product category is invalid.");
        _ = RuleFor(c => c.Regime).NotEmpty().MaximumLength(40);
        _ = RuleFor(c => c.RateType).NotEmpty().MaximumLength(30);
        _ = RuleFor(c => c.Uncl5305CategoryCode).NotEmpty().Must(v => Uncl5305Categories.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected uncl5305 category code is invalid.");
        _ = RuleFor(c => c.NaturaIvaCode).MaximumLength(10);
        _ = RuleFor(c => c.VatexCode).MaximumLength(30).Matches(@"^[^\p{C}]*$");
        _ = RuleFor(c => c.ExemptionReasonKey).MaximumLength(150);
        _ = RuleFor(c => c.LegalNoticeKey).MaximumLength(150);
        _ = RuleFor(c => c.ThresholdAmount).InclusiveBetween(0m, 999_999_999_999m);
        _ = RuleFor(c => c.ThresholdCurrency).Matches("^[A-Za-z]{3}$").When(c => !string.IsNullOrEmpty(c.ThresholdCurrency));
        _ = RuleFor(c => c.Priority).NotNull().InclusiveBetween(1, 1000);
        _ = RuleFor(c => c.ValidFrom).NotNull();
        _ = RuleFor(c => c.ValidTo)
            .Must((c, to) => to >= c.ValidFrom)
            .When(c => c.ValidFrom is not null && c.ValidTo is not null)
            .WithMessage("The valid to field must be a date after or equal to valid from.");
    }

    private void OneOfOrAny(Expression<Func<CreateTaxMatrixRuleCommand, string?>> property, IReadOnlyList<string> values, string message) =>
        _ = RuleFor(property).NotEmpty().Must(v => string.Equals(v, "ANY", StringComparison.Ordinal) || values.Contains(v, StringComparer.Ordinal)).WithMessage(message);
}
