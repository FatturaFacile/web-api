// <copyright file="ApplyNonProfitDefaultsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Validates <see cref="ApplyNonProfitDefaultsCommand"/>.</summary>
public sealed class ApplyNonProfitDefaultsCommandValidator : AbstractValidator<ApplyNonProfitDefaultsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApplyNonProfitDefaultsCommandValidator"/> class.</summary>
    public ApplyNonProfitDefaultsCommandValidator()
    {
        _ = RuleFor(x => x.Amounts)
            .Must(v => v?.Keys.All(key => NonProfitCategories.All.Any(c => string.Equals(c.Code, key, StringComparison.Ordinal))) != false)
            .WithMessage("The amounts name an unknown category.")
            .OverridePropertyName("amounts");
        _ = RuleFor(x => x.Amounts)
            .Must(v => v?.Values.All(a => a >= 0m && a < 10_000_000_000m && a == decimal.Round(a, 2, MidpointRounding.ToZero)) != false)
            .WithMessage("The amounts must be positive with at most two decimals.")
            .OverridePropertyName("amounts");
        _ = RuleFor(x => x.FamilyDiscountPercentage).GreaterThan(0m).LessThanOrEqualTo(100m).OverridePropertyName("family_discount_percentage");
    }
}
