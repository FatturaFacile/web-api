// <copyright file="SpcCharacteristicDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>A control chart characteristic with its specification limits.</summary>
public sealed record SpcCharacteristicDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the unit of measure.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the lower specification limit.</summary>
    public decimal? LowerSpecLimit { get; init; }

    /// <summary>Gets the upper specification limit.</summary>
    public decimal? UpperSpecLimit { get; init; }

    /// <summary>Gets the target.</summary>
    public decimal? Target { get; init; }

    /// <summary>Gets the subgroup size.</summary>
    public int SubgroupSize { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Guid? InstrumentId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
