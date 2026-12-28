// <copyright file="CommercialDocumentLineInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="CommercialDocumentLineInput"/>.</summary>
public sealed class CommercialDocumentLineInputValidator : AbstractValidator<CommercialDocumentLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="CommercialDocumentLineInputValidator"/> class.</summary>
    public CommercialDocumentLineInputValidator()
    {
        _ = RuleFor(l => l.Description).NotEmpty().MaximumLength(255).OverridePropertyName("description");
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(1_000_000m).OverridePropertyName("quantity");
        _ = RuleFor(l => l.UnitPrice).NotNull().InclusiveBetween(0m, 9_999_999m).OverridePropertyName("unit_price");
        _ = RuleFor(l => l.TaxRate).NotNull().InclusiveBetween(0m, 100m).OverridePropertyName("tax_rate");
        _ = RuleFor(l => l.VatNature).MaximumLength(10).OverridePropertyName("vat_nature");
    }
}
