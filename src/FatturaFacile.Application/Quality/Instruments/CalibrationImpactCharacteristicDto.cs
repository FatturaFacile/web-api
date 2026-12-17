// <copyright file="CalibrationImpactCharacteristicDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>The suspect samples of one characteristic.</summary>
public sealed record CalibrationImpactCharacteristicDto
{
    /// <summary>Gets the characteristic.</summary>
    public Guid CharacteristicId { get; init; }

    /// <summary>Gets the code, missing when the characteristic was deleted.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name, missing when the characteristic was deleted.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the number of samples.</summary>
    public int SampleCount { get; init; }

    /// <summary>Gets the lots.</summary>
    public IReadOnlyList<string> Lots { get; init; } = [];
}
