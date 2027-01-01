// <copyright file="SubmitRegistrationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SubmitRegistrationCommand"/>.</summary>
public sealed class SubmitRegistrationCommandValidator : AbstractValidator<SubmitRegistrationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitRegistrationCommandValidator"/> class.</summary>
    public SubmitRegistrationCommandValidator()
    {
        _ = RuleFor(c => c.Input.LegalName).NotEmpty().MaximumLength(255);
        _ = RuleFor(c => c.Input.Country).NotEmpty().Must(v => SupplierPortalVocabulary.Countries.Contains(v, StringComparer.OrdinalIgnoreCase));
        _ = RuleFor(c => c.Input.VatNumber).NotEmpty().MaximumLength(50);
        _ = RuleFor(c => c.Input.TaxCode).MaximumLength(50);
        _ = RuleFor(c => c.Input.AddressLine).NotEmpty().MaximumLength(255);
        _ = RuleFor(c => c.Input.PostalCode).NotEmpty().MaximumLength(20);
        _ = RuleFor(c => c.Input.City).NotEmpty().MaximumLength(120);
        _ = RuleFor(c => c.Input.ContactName).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Input.ContactEmail).NotEmpty().EmailAddress().MaximumLength(255);
        _ = RuleFor(c => c.Input.ContactPhone).MaximumLength(40);
    }
}
