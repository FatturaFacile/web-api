// <copyright file="ValidateVatCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Validates <see cref="ValidateVatCommand"/>.</summary>
public sealed class ValidateVatCommandValidator : AbstractValidator<ValidateVatCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ValidateVatCommandValidator"/> class.</summary>
    public ValidateVatCommandValidator()
    {
        _ = RuleFor(c => c.CountryCode).NotEmpty().Matches("^[A-Za-z]{2}$");
        _ = RuleFor(c => c.VatNumber).NotEmpty().MaximumLength(40);
    }
}
