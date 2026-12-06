// <copyright file="CheckPasswordPolicyQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Validates <see cref="CheckPasswordPolicyQuery"/>.
/// </summary>
public sealed class CheckPasswordPolicyQueryValidator : AbstractValidator<CheckPasswordPolicyQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CheckPasswordPolicyQueryValidator"/> class.
    /// </summary>
    public CheckPasswordPolicyQueryValidator()
    {
        _ = RuleFor(r => r.Password).MaximumLength(256).OverridePropertyName("password");
        _ = When(r => !string.IsNullOrEmpty(r.Email), () =>
            RuleFor(r => r.Email).EmailAddress().MaximumLength(255).OverridePropertyName("email"));
    }
}
