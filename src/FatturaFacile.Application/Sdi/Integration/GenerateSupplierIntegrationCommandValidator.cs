// <copyright file="GenerateSupplierIntegrationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Integration;

/// <summary>
/// Validates <see cref="GenerateSupplierIntegrationCommand"/>.
/// </summary>
public sealed class GenerateSupplierIntegrationCommandValidator : AbstractValidator<GenerateSupplierIntegrationCommand>
{
    private const int DescriptionMaxLength = 1000;
    private const int NotesMaxLength = 2000;
    private const decimal MaxRate = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateSupplierIntegrationCommandValidator"/> class.
    /// </summary>
    public GenerateSupplierIntegrationCommandValidator()
    {
        _ = RuleFor(c => c.SupplyKind)
            .Must(kind => string.Equals(kind, "goods", StringComparison.Ordinal) || string.Equals(kind, "services", StringComparison.Ordinal))
            .WithMessage("The selected supply kind is invalid.")
            .When(c => !string.IsNullOrEmpty(c.SupplyKind))
            .OverridePropertyName("supply_kind");
        _ = RuleFor(c => c.TaxRate)
            .InclusiveBetween(0m, MaxRate)
            .WithMessage("The tax rate field must be between 0 and 100.")
            .When(c => c.TaxRate is not null)
            .OverridePropertyName("tax_rate");
        _ = RuleFor(c => c.VatNature)
            .Must(VatNatures.IsIssuable)
            .WithMessage("The selected vat nature is invalid.")
            .When(c => !string.IsNullOrEmpty(c.VatNature))
            .OverridePropertyName("vat_nature");
        _ = RuleFor(c => c.Description)
            .MaximumLength(DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 1000 characters.")
            .OverridePropertyName("description");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }
}
