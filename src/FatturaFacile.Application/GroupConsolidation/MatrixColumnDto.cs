// <copyright file="MatrixColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A column of the worksheet.</summary>
public sealed record MatrixColumnDto
{
    /// <summary>Gets the key the cells use.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the type: entity, aggregate, gaap, phase_1, phase_2, phase_3 or final.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the name of the entity.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the currency of the entity.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the share aggregated, in percent.</summary>
    public string? SharePct { get; init; }
}
