// <copyright file="LookupViesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of a VIES lookup.</summary>
public sealed class LookupViesCommandValidator : AbstractValidator<LookupViesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LookupViesCommandValidator"/> class.</summary>
    public LookupViesCommandValidator()
    {
        _ = RuleFor(c => c.CountryCode).NotEmpty().Length(2).OverridePropertyName("country_code");
        _ = RuleFor(c => c.VatNumber).NotEmpty().MaximumLength(30).OverridePropertyName("vat_number");
    }
}
