// <copyright file="CreatePrivacySubprocessorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Subprocessors;

/// <summary>
/// Validates <see cref="CreatePrivacySubprocessorCommand"/> with the inline rules of Laravel "PrivacyComplianceController::storeSubprocessor".
/// </summary>
public sealed class CreatePrivacySubprocessorCommandValidator : AbstractValidator<CreatePrivacySubprocessorCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePrivacySubprocessorCommandValidator"/> class.
    /// </summary>
    public CreatePrivacySubprocessorCommandValidator()
    {
        _ = RuleFor(c => c.Name).RequiredText("name", PrivacySubprocessor.NameMaxLength);
        _ = RuleFor(c => c.ServiceType).RequiredText("service_type", PrivacySubprocessor.ServiceTypeMaxLength);
        _ = RuleFor(c => c.CountryCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The country code field is required.")
            .Length(2)
            .WithMessage("The country code field must be 2 characters.")
            .OverridePropertyName("country_code");
        _ = RuleFor(c => c.SafeguardMechanism).OptionalText("safeguard_mechanism", PrivacySubprocessor.SafeguardMaxLength);
    }
}
