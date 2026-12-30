// <copyright file="BillingLineValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Validates a line of an invoice or quote.</summary>
public sealed class BillingLineValidator : AbstractValidator<BillingLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="BillingLineValidator"/> class.</summary>
    public BillingLineValidator()
    {
        _ = RuleFor(l => l.Description).MaximumLength(BillingLimits.DescriptionLength).OverridePropertyName("description");
        _ = RuleFor(l => l.Quantity).InclusiveBetween(-ToolAmounts.MaximumAmount, ToolAmounts.MaximumAmount).OverridePropertyName("quantity");
        _ = RuleFor(l => l.UnitPrice).InclusiveBetween(-ToolAmounts.MaximumAmount, ToolAmounts.MaximumAmount).OverridePropertyName("unit_price");
        _ = RuleFor(l => l.VatRate).InclusiveBetween(0m, 100m).OverridePropertyName("vat_rate");
    }
}
