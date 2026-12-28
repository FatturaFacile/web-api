// <copyright file="PosOrderLineInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="PosOrderLineInput"/>.</summary>
public sealed class PosOrderLineInputValidator : AbstractValidator<PosOrderLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="PosOrderLineInputValidator"/> class.</summary>
    public PosOrderLineInputValidator()
    {
        _ = RuleFor(l => l.ProductId).NotEmpty().OverridePropertyName("product_id");
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(999_999m).OverridePropertyName("quantity");
        _ = RuleFor(l => l.UnitPriceNet).InclusiveBetween(0m, 9_999_999m).OverridePropertyName("unit_price_net");
        _ = RuleFor(l => l.DiscountPercent).InclusiveBetween(0m, 100m).OverridePropertyName("discount_percent");
        _ = RuleFor(l => l.Description).MaximumLength(255).OverridePropertyName("description");
        _ = RuleFor(l => l.BarcodeScanned).MaximumLength(64).OverridePropertyName("barcode_scanned");
    }
}
