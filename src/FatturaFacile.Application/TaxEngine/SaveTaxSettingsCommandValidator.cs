// <copyright file="SaveTaxSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="SaveTaxSettingsCommand"/>.</summary>
public sealed class SaveTaxSettingsCommandValidator : AbstractValidator<SaveTaxSettingsCommand>
{
    private static readonly string[] Countries = ["CH", "IT"];

    /// <summary>Initializes a new instance of the <see cref="SaveTaxSettingsCommandValidator"/> class.</summary>
    public SaveTaxSettingsCommandValidator()
    {
        _ = RuleFor(c => c.FiscalCountry)
            .Must(v => !v.HasValue || (v.Value is not null && Countries.Contains(v.Value, StringComparer.Ordinal)))
            .WithMessage("The selected fiscal country is invalid.");
        _ = RuleFor(c => c.ViesActive).Must(v => !v.HasValue || v.Value is not null).WithMessage("The VIES active field must be true or false.");
        _ = RuleFor(c => c.OssVoluntaryOptIn).Must(v => !v.HasValue || v.Value is not null).WithMessage("The OSS voluntary opt in field must be true or false.");
        _ = RuleFor(c => c.IossRegistered).Must(v => !v.HasValue || v.Value is not null).WithMessage("The IOSS registered field must be true or false.");
        _ = RuleFor(c => c.ChMailOrderOptIn).Must(v => !v.HasValue || v.Value is not null).WithMessage("The CH mail order opt in field must be true or false.");
        _ = RuleFor(c => c.VatIdentificationNumber)
            .Must(v => v.Value is null || v.Value.Length <= 30)
            .WithMessage("The VAT identification number must not be greater than 30 characters.");
        _ = RuleFor(c => c.IossNumber).Must(v => v.Value is null || v.Value.Length <= 20).WithMessage("The IOSS number must not be greater than 20 characters.");
    }
}
