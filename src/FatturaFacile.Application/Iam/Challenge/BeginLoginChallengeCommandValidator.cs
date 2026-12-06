// <copyright file="BeginLoginChallengeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Validates <see cref="BeginLoginChallengeCommand"/>.
/// </summary>
public sealed class BeginLoginChallengeCommandValidator : AbstractValidator<BeginLoginChallengeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BeginLoginChallengeCommandValidator"/> class.
    /// </summary>
    public BeginLoginChallengeCommandValidator()
    {
        _ = RuleFor(r => r.Email).NotEmpty().MaximumLength(255).OverridePropertyName("email");
        _ = RuleFor(r => r.Password).NotEmpty().MaximumLength(255).OverridePropertyName("password");
        _ = RuleFor(r => r.TrustedDeviceToken).MaximumLength(64).OverridePropertyName("trusted_device_token");
    }
}
