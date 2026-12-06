// <copyright file="ConfirmTwoFactorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Validates <see cref="ConfirmTwoFactorCommand"/>.
/// </summary>
public sealed class ConfirmTwoFactorCommandValidator : AbstractValidator<ConfirmTwoFactorCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmTwoFactorCommandValidator"/> class.
    /// </summary>
    public ConfirmTwoFactorCommandValidator()
    {
        _ = RuleFor(r => r.Code).NotEmpty().MaximumLength(16).OverridePropertyName("code");
    }
}
