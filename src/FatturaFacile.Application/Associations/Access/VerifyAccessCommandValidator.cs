// <copyright file="VerifyAccessCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Access;

/// <summary>
/// Validates <see cref="VerifyAccessCommand"/>.
/// </summary>
public sealed class VerifyAccessCommandValidator : AbstractValidator<VerifyAccessCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerifyAccessCommandValidator"/> class.
    /// </summary>
    public VerifyAccessCommandValidator()
    {
        _ = RuleFor(x => x.Credential)
            .NotEmpty()
            .MaximumLength(255);

        _ = RuleFor(x => x.Direction)
            .Must(d => d is null
                || string.Equals(d, "in", StringComparison.Ordinal)
                || string.Equals(d, "out", StringComparison.Ordinal))
            .WithMessage("Direction must be either 'in' or 'out'.");
    }
}
