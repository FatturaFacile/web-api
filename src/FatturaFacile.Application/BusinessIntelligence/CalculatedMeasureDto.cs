// <copyright file="CalculatedMeasureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A calculated measure.</summary>
public sealed record CalculatedMeasureDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dataset key.</summary>
    public string Dataset { get; init; } = string.Empty;

    /// <summary>Gets the measure key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the formula.</summary>
    public string Formula { get; init; } = string.Empty;

    /// <summary>Gets the unit.</summary>
    public string Unit { get; init; } = string.Empty;

    /// <summary>Gets the number of decimals.</summary>
    public int Scale { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
