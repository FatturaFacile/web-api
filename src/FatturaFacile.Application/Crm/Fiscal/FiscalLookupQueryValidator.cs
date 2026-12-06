// <copyright file="FiscalLookupQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Validates <see cref="FiscalLookupQuery"/> with the rules of Laravel "FiscalLookupRequest".
/// </summary>
public sealed class FiscalLookupQueryValidator : AbstractValidator<FiscalLookupQuery>
{
    /// <summary>
    /// The longest accepted identifier.
    /// </summary>
    public const int IdentifierMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="FiscalLookupQueryValidator"/> class.
    /// </summary>
    public FiscalLookupQueryValidator()
    {
        _ = RuleFor(q => q.Country)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The country field is required.")
            .Must(country => FiscalIdentifiers.IsSupportedCountry(country!.Trim().ToUpperInvariant()))
            .WithMessage("The selected country is invalid.")
            .OverridePropertyName("country");
        _ = RuleFor(q => q.VatNumber)
            .NotEmpty()
            .WithMessage("The vat number field is required when uid number is not present.")
            .When(q => string.IsNullOrWhiteSpace(q.UidNumber))
            .OverridePropertyName("vat_number");
        _ = RuleFor(q => q.UidNumber)
            .NotEmpty()
            .WithMessage("The uid number field is required when vat number is not present.")
            .When(q => string.IsNullOrWhiteSpace(q.VatNumber))
            .OverridePropertyName("uid_number");
        _ = RuleFor(q => q.VatNumber)
            .MaximumLength(IdentifierMaxLength)
            .WithMessage("The vat number field must not be greater than 30 characters.")
            .OverridePropertyName("vat_number");
        _ = RuleFor(q => q.UidNumber)
            .MaximumLength(IdentifierMaxLength)
            .WithMessage("The uid number field must not be greater than 30 characters.")
            .OverridePropertyName("uid_number");
    }
}
