// <copyright file="SaveCrmQuoteConfigurationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Validates <see cref="SaveCrmQuoteConfigurationCommand"/>.</summary>
public sealed class SaveCrmQuoteConfigurationCommandValidator : AbstractValidator<SaveCrmQuoteConfigurationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmQuoteConfigurationCommandValidator"/> class.</summary>
    public SaveCrmQuoteConfigurationCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(200).OverridePropertyName("name");
        _ = RuleFor(c => c.Quantity).NotNull().When(c => c.Id is null && c.ProductConfigurationId is null).OverridePropertyName("quantity");
        _ = RuleFor(c => c.Quantity).GreaterThan(0m).LessThanOrEqualTo(999_999_999m).OverridePropertyName("quantity");
        _ = RuleFor(c => c.UnitPrice).NotNull().When(c => c.Id is null && c.ProductConfigurationId is null).OverridePropertyName("unit_price");
        _ = RuleFor(c => c.UnitPrice).InclusiveBetween(0m, 9_999_999_999m).OverridePropertyName("unit_price");
        _ = RuleFor(c => c.Currency).Length(3).OverridePropertyName("currency");
        _ = RuleFor(c => c.ExtraDiscountPercent).InclusiveBetween(0m, 100m).OverridePropertyName("extra_discount_percent");
    }
}
