// <copyright file="RevokeOtherSessionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Validates <see cref="RevokeOtherSessionsCommand"/>.
/// </summary>
public sealed class RevokeOtherSessionsCommandValidator : AbstractValidator<RevokeOtherSessionsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RevokeOtherSessionsCommandValidator"/> class.
    /// </summary>
    public RevokeOtherSessionsCommandValidator()
    {
        _ = RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(255).OverridePropertyName("current_password");
    }
}
