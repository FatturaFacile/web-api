// <copyright file="ResendVerificationEmailCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Validates <see cref="ResendVerificationEmailCommand"/>.
/// </summary>
public sealed class ResendVerificationEmailCommandValidator : AbstractValidator<ResendVerificationEmailCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResendVerificationEmailCommandValidator"/> class.
    /// </summary>
    public ResendVerificationEmailCommandValidator()
    {
        _ = RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(255).OverridePropertyName("email");
    }
}
