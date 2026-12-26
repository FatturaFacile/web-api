// <copyright file="DetectDuplicatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MasterData;

/// <summary>Validates <see cref="DetectDuplicatesCommand"/>.</summary>
public sealed class DetectDuplicatesCommandValidator : AbstractValidator<DetectDuplicatesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DetectDuplicatesCommandValidator"/> class.</summary>
    public DetectDuplicatesCommandValidator()
    {
        _ = RuleFor(c => c.CompanyName).MaximumLength(255).OverridePropertyName("company_name");
        _ = RuleFor(c => c.FirstName).MaximumLength(120).OverridePropertyName("first_name");
        _ = RuleFor(c => c.LastName).MaximumLength(120).OverridePropertyName("last_name");
        _ = RuleFor(c => c.VatNumber).MaximumLength(40).OverridePropertyName("vat_number");
        _ = RuleFor(c => c.UidNumber).MaximumLength(40).OverridePropertyName("uid_number");
        _ = RuleFor(c => c.FiscalCode).MaximumLength(40).OverridePropertyName("fiscal_code");
        _ = RuleFor(c => c.Iban).MaximumLength(40).OverridePropertyName("iban");
        _ = RuleFor(c => c.Email).MaximumLength(190).OverridePropertyName("email");
        _ = RuleFor(c => c.Phone).MaximumLength(40).OverridePropertyName("phone");
        _ = RuleFor(c => c.Type).MaximumLength(30).OverridePropertyName("type");
        _ = RuleFor(c => c.Country).Length(2).When(c => c.Country is not null).OverridePropertyName("country");
    }
}
