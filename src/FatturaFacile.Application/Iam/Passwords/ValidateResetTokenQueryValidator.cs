// <copyright file="ValidateResetTokenQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Validates <see cref="ValidateResetTokenQuery"/>.
/// </summary>
public sealed class ValidateResetTokenQueryValidator : AbstractValidator<ValidateResetTokenQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ValidateResetTokenQueryValidator"/> class.
    /// </summary>
    public ValidateResetTokenQueryValidator()
    {
        _ = RuleFor(r => r.Token).NotEmpty().MaximumLength(255).OverridePropertyName("token");
    }
}
