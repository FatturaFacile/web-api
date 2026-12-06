// <copyright file="ResetPasswordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Validates <see cref="ResetPasswordCommand"/>.
/// </summary>
public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResetPasswordCommandValidator"/> class.
    /// </summary>
    public ResetPasswordCommandValidator()
    {
        _ = RuleFor(r => r.Token).NotEmpty().MaximumLength(255).OverridePropertyName("token");
        _ = RuleFor(r => r.Password).NotEmpty().MaximumLength(256).OverridePropertyName("password");
        _ = RuleFor(r => r.PasswordConfirmation)
            .Equal(r => r.Password)
            .WithMessage("The password confirmation does not match.")
            .OverridePropertyName("password");
    }
}
