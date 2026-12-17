// <copyright file="SpcPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>A point of the control chart.</summary>
public sealed record SpcPointDto
{
    /// <summary>Gets the sample.</summary>
    public Guid SampleId { get; init; }

    /// <summary>Gets when it was measured.</summary>
    public DateTime SampledAt { get; init; }

    /// <summary>Gets the lot.</summary>
    public string? Lot { get; init; }

    /// <summary>Gets the mean.</summary>
    public decimal Mean { get; init; }

    /// <summary>Gets the range.</summary>
    public decimal Range { get; init; }
}
