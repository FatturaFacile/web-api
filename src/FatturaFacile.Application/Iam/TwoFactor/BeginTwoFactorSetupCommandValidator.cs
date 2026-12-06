// <copyright file="BeginTwoFactorSetupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Validates <see cref="BeginTwoFactorSetupCommand"/>.
/// </summary>
public sealed class BeginTwoFactorSetupCommandValidator : AbstractValidator<BeginTwoFactorSetupCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BeginTwoFactorSetupCommandValidator"/> class.
    /// </summary>
    public BeginTwoFactorSetupCommandValidator()
    {
        _ = RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(255).OverridePropertyName("current_password");
    }
}
