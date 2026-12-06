// <copyright file="RegisterTenantCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Registration;

/// <summary>
/// Validates <see cref="RegisterTenantCommand"/>. The password is checked against the default policy by the handler; only the countries whose tax identifiers can be verified (IT and CH) can register.
/// </summary>
public sealed class RegisterTenantCommandValidator : AbstractValidator<RegisterTenantCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterTenantCommandValidator"/> class.
    /// </summary>
    public RegisterTenantCommandValidator()
    {
        _ = RuleFor(r => r.FirstName).NotEmpty().MaximumLength(100).OverridePropertyName("first_name");
        _ = RuleFor(r => r.LastName).NotEmpty().MaximumLength(100).OverridePropertyName("last_name");
        _ = RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(255).OverridePropertyName("email");
        _ = RuleFor(r => r.Password).NotEmpty().MaximumLength(256).OverridePropertyName("password");
        _ = RuleFor(r => r.PasswordConfirmation)
            .Equal(r => r.Password)
            .WithMessage("The password confirmation does not match.")
            .OverridePropertyName("password");
        _ = RuleFor(r => r.CompanyName).NotEmpty().MaximumLength(255).OverridePropertyName("company_name");
        _ = RuleFor(r => r.Country)
            .NotEmpty()
            .Must(country => FiscalIdentifiers.IsSupportedCountry(country!.Trim().ToUpperInvariant()))
            .WithMessage("The selected country is invalid.")
            .OverridePropertyName("country");
        _ = RuleFor(r => r.TaxId).NotEmpty().MaximumLength(30).OverridePropertyName("tax_id");
        _ = RuleFor(r => r.TaxId)
            .Must((command, taxId) => FiscalIdentifiers.IsValid(command.Country?.Trim().ToUpperInvariant(), taxId))
            .When(r => !string.IsNullOrWhiteSpace(r.TaxId) && FiscalIdentifiers.IsSupportedCountry(r.Country?.Trim().ToUpperInvariant()))
            .WithMessage("The tax identifier is not valid for the selected country.")
            .OverridePropertyName("tax_id");
        _ = RuleFor(r => r.TermsAccepted).Must(accepted => accepted == true).WithMessage("The terms must be accepted.").OverridePropertyName("terms_accepted");
        _ = RuleFor(r => r.PrivacyAccepted).Must(accepted => accepted == true).WithMessage("The privacy notice must be accepted.").OverridePropertyName("privacy_accepted");
    }
}
