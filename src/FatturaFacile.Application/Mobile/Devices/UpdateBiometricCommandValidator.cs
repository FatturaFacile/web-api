// <copyright file="UpdateBiometricCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Validates <see cref="UpdateBiometricCommand"/>.
/// </summary>
public sealed class UpdateBiometricCommandValidator : AbstractValidator<UpdateBiometricCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBiometricCommandValidator"/> class.</summary>
    public UpdateBiometricCommandValidator()
    {
        _ = RuleFor(c => c.BiometricEnrolled)
            .NotNull()
            .WithMessage("The biometric enrolled field is required.")
            .OverridePropertyName("biometric_enrolled");
    }
}
