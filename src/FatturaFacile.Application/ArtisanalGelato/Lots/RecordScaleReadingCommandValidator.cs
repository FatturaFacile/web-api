// <copyright file="RecordScaleReadingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Validates <see cref="RecordScaleReadingCommand"/>.
/// </summary>
public sealed class RecordScaleReadingCommandValidator : AbstractValidator<RecordScaleReadingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordScaleReadingCommandValidator"/> class.
    /// </summary>
    public RecordScaleReadingCommandValidator()
    {
        _ = RuleFor(x => x.Grams.Value)
            .GreaterThan(0m)
            .LessThanOrEqualTo(1_000_000m)
            .When(x => x.Grams.Value.HasValue);

        _ = RuleFor(x => x.Device.Value)
            .MaximumLength(64)
            .When(x => x.Device.Value is not null);
    }
}
