// <copyright file="RotateScimTokenCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Validates <see cref="RotateScimTokenCommand"/>.
/// </summary>
public sealed class RotateScimTokenCommandValidator : AbstractValidator<RotateScimTokenCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RotateScimTokenCommandValidator"/> class.
    /// </summary>
    public RotateScimTokenCommandValidator()
    {
        _ = RuleFor(r => r.ExpiresInDays!.Value)
            .InclusiveBetween(1, 730)
            .When(r => r.ExpiresInDays is not null)
            .OverridePropertyName("expires_in_days");
    }
}
