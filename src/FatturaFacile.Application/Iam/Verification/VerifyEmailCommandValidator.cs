// <copyright file="VerifyEmailCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Validates <see cref="VerifyEmailCommand"/>.
/// </summary>
public sealed class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerifyEmailCommandValidator"/> class.
    /// </summary>
    public VerifyEmailCommandValidator()
    {
        _ = RuleFor(r => r.Token).NotEmpty().MaximumLength(255).OverridePropertyName("token");
    }
}
