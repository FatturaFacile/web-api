// <copyright file="PreviewOrderPricingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Validates a pricing preview request (Laravel "PurchasePricingPreviewRequest").
/// </summary>
public sealed class PreviewOrderPricingQueryValidator : AbstractValidator<PreviewOrderPricingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewOrderPricingQueryValidator"/> class.
    /// </summary>
    public PreviewOrderPricingQueryValidator()
    {
        _ = RuleFor(q => q.Input.Quantity.Value)
            .NotNull()
            .WithMessage("The quantity field is required.")
            .OverridePropertyName("quantity");
        _ = RuleFor(q => q.Input.Quantity.Value)
            .Must(value => value > 0m)
            .WithMessage("The quantity field must be greater than 0.")
            .When(q => q.Input.Quantity.Value is not null)
            .OverridePropertyName("quantity");
        _ = RuleFor(q => q.Input.UnitPrice.Value)
            .NotNull()
            .WithMessage("The unit price field is required.")
            .OverridePropertyName("unit_price");
        _ = RuleFor(q => q.Input.UnitPrice.Value)
            .Must(value => value >= 0m)
            .WithMessage("The unit price field must be at least 0.")
            .When(q => q.Input.UnitPrice.Value is not null)
            .OverridePropertyName("unit_price");
        _ = RuleFor(q => q.Input.UomConversionFactor.Value)
            .Must(value => value > 0m)
            .WithMessage("The uom conversion factor field must be greater than 0.")
            .When(q => q.Input.UomConversionFactor.Value is not null)
            .OverridePropertyName("uom_conversion_factor");
        _ = RuleFor(q => q.Input.ExchangeRate.Value)
            .Must(value => value > 0m)
            .WithMessage("The exchange rate field must be greater than 0.")
            .When(q => q.Input.ExchangeRate.Value is not null)
            .OverridePropertyName("exchange_rate");
        _ = RuleFor(q => q.Input.TaxRate.Value)
            .InclusiveBetween(from: 0m, to: ProcurementLimits.MaxPercent)
            .WithMessage("The tax rate field must be between 0 and 100.")
            .When(q => q.Input.TaxRate.Value is not null)
            .OverridePropertyName("tax_rate");
        _ = When(q => q.Input.DiscountCascade.Value is { Count: > 0 }, () =>
            RuleFor(q => q.Input.DiscountCascade.Value).Custom((steps, context) => ValidateSteps(steps!, context)));
    }

    private static void ValidateSteps(IReadOnlyList<decimal> steps, ValidationContext<PreviewOrderPricingQuery> context)
    {
        for (var index = 0; index < steps.Count; index++)
        {
            if (steps[index] is < 0m or > ProcurementLimits.MaxPercent)
            {
                var field = "discount_cascade." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be between 0 and 100.");
            }
        }
    }
}
