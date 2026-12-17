// <copyright file="SpcCapabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The process capability.</summary>
public sealed record SpcCapabilityDto
{
    /// <summary>Gets the grand mean.</summary>
    public decimal Mean { get; init; }

    /// <summary>Gets the within subgroup sigma.</summary>
    public decimal SigmaWithin { get; init; }

    /// <summary>Gets the overall sigma.</summary>
    public decimal SigmaOverall { get; init; }

    /// <summary>Gets Cp.</summary>
    public decimal? Cp { get; init; }

    /// <summary>Gets Cpk.</summary>
    public decimal? Cpk { get; init; }

    /// <summary>Gets Pp.</summary>
    public decimal? Pp { get; init; }

    /// <summary>Gets Ppk.</summary>
    public decimal? Ppk { get; init; }

    /// <summary>Gets the number of measurements.</summary>
    public int MeasurementCount { get; init; }
}
