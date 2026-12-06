// <copyright file="UpdateTwoFactorPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Validates <see cref="UpdateTwoFactorPolicyCommand"/>.
/// </summary>
public sealed class UpdateTwoFactorPolicyCommandValidator : AbstractValidator<UpdateTwoFactorPolicyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTwoFactorPolicyCommandValidator"/> class.
    /// </summary>
    public UpdateTwoFactorPolicyCommandValidator()
    {
        _ = RuleFor(r => r.RequireTwoFactor).NotNull().OverridePropertyName("require_two_factor");
    }
}
