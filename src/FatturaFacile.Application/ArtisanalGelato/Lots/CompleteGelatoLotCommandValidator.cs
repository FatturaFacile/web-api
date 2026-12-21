// <copyright file="CompleteGelatoLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Validates <see cref="CompleteGelatoLotCommand"/>.
/// </summary>
public sealed class CompleteGelatoLotCommandValidator : AbstractValidator<CompleteGelatoLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteGelatoLotCommandValidator"/> class.
    /// </summary>
    public CompleteGelatoLotCommandValidator()
    {
        _ = RuleFor(x => x.GelatoVolumeLiters.Value)
            .GreaterThan(0m)
            .LessThanOrEqualTo(10_000m)
            .When(x => x.GelatoVolumeLiters.Value.HasValue);

        _ = RuleFor(x => x.YieldGrams.Value)
            .GreaterThan(0m)
            .LessThanOrEqualTo(1_000_000m)
            .When(x => x.YieldGrams.Value.HasValue);

        _ = RuleFor(x => x.YieldTubs.Value)
            .InclusiveBetween(0, 10_000)
            .When(x => x.YieldTubs.Value.HasValue);

        _ = RuleFor(x => x.AgingMinutes.Value)
            .InclusiveBetween(0, 100_000)
            .When(x => x.AgingMinutes.Value.HasValue);
    }
}
