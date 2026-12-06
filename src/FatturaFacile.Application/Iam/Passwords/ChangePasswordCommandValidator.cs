// <copyright file="ChangePasswordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Validates <see cref="ChangePasswordCommand"/>.
/// </summary>
public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangePasswordCommandValidator"/> class.
    /// </summary>
    public ChangePasswordCommandValidator()
    {
        _ = RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(255).OverridePropertyName("current_password");
        _ = RuleFor(r => r.Password).NotEmpty().MaximumLength(256).OverridePropertyName("password");
        _ = RuleFor(r => r.PasswordConfirmation)
            .Equal(r => r.Password)
            .WithMessage("The password confirmation does not match.")
            .OverridePropertyName("password");
        _ = RuleFor(r => r.Password)
            .NotEqual(r => r.CurrentPassword)
            .WithMessage("The new password must be different from the current password.")
            .OverridePropertyName("password");
        _ = RuleFor(r => r.Code).MaximumLength(16).OverridePropertyName("code");
        _ = RuleFor(r => r.RecoveryCode).MaximumLength(32).OverridePropertyName("recovery_code");
    }
}
