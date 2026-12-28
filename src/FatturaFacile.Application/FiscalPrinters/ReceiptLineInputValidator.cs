// <copyright file="ReceiptLineInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The rules of a line.</summary>
public sealed class ReceiptLineInputValidator : AbstractValidator<ReceiptLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="ReceiptLineInputValidator"/> class.</summary>
    public ReceiptLineInputValidator()
    {
        _ = RuleFor(l => l.Description).NotEmpty().MaximumLength(255).OverridePropertyName("description");
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(999_999m).OverridePropertyName("quantity");
        _ = RuleFor(l => l.UnitPrice).NotNull().InclusiveBetween(0m, 99_999_999m).OverridePropertyName("unit_price");
        _ = RuleFor(l => l.TaxRate).NotNull().InclusiveBetween(0m, 100m).OverridePropertyName("tax_rate");
        _ = RuleFor(l => l.VatNature).Matches(@"^[Nn][1-6](\.[0-9])?$").When(l => !string.IsNullOrEmpty(l.VatNature)).OverridePropertyName("vat_nature");
    }
}
