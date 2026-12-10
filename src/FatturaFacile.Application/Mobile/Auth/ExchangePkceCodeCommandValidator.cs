// <copyright file="ExchangePkceCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Devices;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// Validates <see cref="ExchangePkceCodeCommand"/>.
/// </summary>
public sealed class ExchangePkceCodeCommandValidator : DeviceRegistrationValidator<ExchangePkceCodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExchangePkceCodeCommandValidator"/> class.</summary>
    public ExchangePkceCodeCommandValidator()
    {
        _ = RuleFor(c => c.Code)
            .NotEmpty()
            .WithMessage("The code field is required.");
        _ = RuleFor(c => c.CodeVerifier)
            .NotEmpty()
            .WithMessage("The code verifier field is required.")
            .OverridePropertyName("code_verifier");
        _ = RuleFor(c => c.CodeVerifier)
            .MinimumLength(43)
            .WithMessage("The code verifier field must be at least 43 characters.")
            .MaximumLength(128)
            .WithMessage("The code verifier field must not be greater than 128 characters.")
            .When(c => !string.IsNullOrEmpty(c.CodeVerifier))
            .OverridePropertyName("code_verifier");
    }
}
