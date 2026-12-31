// <copyright file="VcardInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Validates the lengths of a business card, both when it is built and when it is printed.</summary>
public sealed class VcardInputValidator : AbstractValidator<VcardInput>
{
    /// <summary>Initializes a new instance of the <see cref="VcardInputValidator"/> class.</summary>
    public VcardInputValidator()
    {
        _ = RuleFor(c => c.FirstName).MaximumLength(50).OverridePropertyName("first_name");
        _ = RuleFor(c => c.LastName).MaximumLength(50).OverridePropertyName("last_name");
        _ = RuleFor(c => c.JobTitle).MaximumLength(70).OverridePropertyName("job_title");
        _ = RuleFor(c => c.Company).MaximumLength(70).OverridePropertyName("company");
        _ = RuleFor(c => c.Street).MaximumLength(90).OverridePropertyName("street");
        _ = RuleFor(c => c.PostalCode).MaximumLength(16).OverridePropertyName("postal_code");
        _ = RuleFor(c => c.City).MaximumLength(35).OverridePropertyName("city");
        _ = RuleFor(c => c.Country).MaximumLength(2).OverridePropertyName("country");
        _ = RuleFor(c => c.CountryName).MaximumLength(60).OverridePropertyName("country_name");
        _ = RuleFor(c => c.Phone).MaximumLength(40).OverridePropertyName("phone");
        _ = RuleFor(c => c.Mobile).MaximumLength(40).OverridePropertyName("mobile");
        _ = RuleFor(c => c.Email).MaximumLength(120).OverridePropertyName("email");
        _ = RuleFor(c => c.Website).MaximumLength(120).OverridePropertyName("website");
    }
}
