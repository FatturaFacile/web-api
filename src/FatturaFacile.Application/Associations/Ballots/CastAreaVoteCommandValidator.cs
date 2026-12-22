// <copyright file="CastAreaVoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Validates <see cref="CastAreaVoteCommand"/>.
/// </summary>
public sealed class CastAreaVoteCommandValidator : AbstractValidator<CastAreaVoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CastAreaVoteCommandValidator"/> class.
    /// </summary>
    public CastAreaVoteCommandValidator()
    {
        _ = RuleFor(x => x.Choice)
            .NotEmpty()
            .MaximumLength(100);
    }
}
