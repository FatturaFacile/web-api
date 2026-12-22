// <copyright file="RecordGelatoHaccpReadingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Validates <see cref="RecordGelatoHaccpReadingsCommand"/>.
/// </summary>
public sealed class RecordGelatoHaccpReadingsCommandValidator : AbstractValidator<RecordGelatoHaccpReadingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordGelatoHaccpReadingsCommandValidator"/> class.
    /// </summary>
    public RecordGelatoHaccpReadingsCommandValidator()
    {
        _ = RuleFor(x => x.Readings.Value)
            .NotNull().WithMessage("The readings field is required.")
            .Must(r => r is { Count: >= 1 and <= 500 })
            .WithMessage("The readings field must have between 1 and 500 items.");

        _ = RuleForEach(x => x.Readings.Value)
            .ChildRules(reading =>
            {
                _ = reading.RuleFor(r => r.At).NotNull().WithMessage("The at field is required.");
                _ = reading.RuleFor(r => r.TemperatureCelsius)
                    .NotNull().WithMessage("The temperature_celsius field is required.")
                    .InclusiveBetween(-60m, 150m);
                _ = reading.RuleFor(r => r.Phase)
                    .Must(GelatoHaccpPhases.IsValid)
                    .WithMessage("The selected phase is invalid.")
                    .When(r => !string.IsNullOrEmpty(r.Phase));
            })
            .When(x => x.Readings.Value is not null);
    }
}
