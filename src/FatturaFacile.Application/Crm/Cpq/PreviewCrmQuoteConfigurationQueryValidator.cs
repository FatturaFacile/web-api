// <copyright file="PreviewCrmQuoteConfigurationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Validates <see cref="PreviewCrmQuoteConfigurationQuery"/>.</summary>
public sealed class PreviewCrmQuoteConfigurationQueryValidator : AbstractValidator<PreviewCrmQuoteConfigurationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewCrmQuoteConfigurationQueryValidator"/> class.</summary>
    public PreviewCrmQuoteConfigurationQueryValidator()
    {
        _ = RuleFor(c => c.Input.Quantity).GreaterThan(0m).LessThanOrEqualTo(999_999_999m).OverridePropertyName("quantity");
        _ = RuleFor(c => c.Input.UnitPrice).InclusiveBetween(0m, 9_999_999_999m).OverridePropertyName("unit_price");
        _ = RuleFor(c => c.Input.ExtraDiscountPercent).InclusiveBetween(0m, 100m).OverridePropertyName("extra_discount_percent");
    }
}
