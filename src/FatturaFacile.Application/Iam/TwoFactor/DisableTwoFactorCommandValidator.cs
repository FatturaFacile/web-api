// <copyright file="DisableTwoFactorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Validates <see cref="DisableTwoFactorCommand"/>: one of the codes is required.
/// </summary>
public sealed class DisableTwoFactorCommandValidator : AbstractValidator<DisableTwoFactorCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DisableTwoFactorCommandValidator"/> class.
    /// </summary>
    public DisableTwoFactorCommandValidator()
    {
        _ = RuleFor(r => r.Code)
            .NotEmpty()
            .When(r => string.IsNullOrEmpty(r.RecoveryCode))
            .WithMessage("The code field is required when the recovery code is not present.")
            .OverridePropertyName("code");
        _ = RuleFor(r => r.Code).MaximumLength(16).OverridePropertyName("code");
        _ = RuleFor(r => r.RecoveryCode).MaximumLength(32).OverridePropertyName("recovery_code");
    }
}
