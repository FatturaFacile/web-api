// <copyright file="RegenerateRecoveryCodesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Validates <see cref="RegenerateRecoveryCodesCommand"/>.
/// </summary>
public sealed class RegenerateRecoveryCodesCommandValidator : AbstractValidator<RegenerateRecoveryCodesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegenerateRecoveryCodesCommandValidator"/> class.
    /// </summary>
    public RegenerateRecoveryCodesCommandValidator()
    {
        _ = RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(255).OverridePropertyName("current_password");
    }
}
