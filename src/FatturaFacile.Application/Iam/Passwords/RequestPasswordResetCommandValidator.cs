// <copyright file="RequestPasswordResetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Validates <see cref="RequestPasswordResetCommand"/>.
/// </summary>
public sealed class RequestPasswordResetCommandValidator : AbstractValidator<RequestPasswordResetCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RequestPasswordResetCommandValidator"/> class.
    /// </summary>
    public RequestPasswordResetCommandValidator()
    {
        _ = RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(255).OverridePropertyName("email");
    }
}
