// <copyright file="CalibrationImpactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>The SPC samples to review after a calibration.</summary>
public sealed record CalibrationImpactDto
{
    /// <summary>Gets the day of the previous calibration.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the day of this calibration.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the number of samples.</summary>
    public int SampleCount { get; init; }

    /// <summary>Gets the samples by characteristic.</summary>
    public IReadOnlyList<CalibrationImpactCharacteristicDto> Characteristics { get; init; } = [];
}
