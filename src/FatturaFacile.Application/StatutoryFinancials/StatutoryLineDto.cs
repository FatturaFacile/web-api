// <copyright file="StatutoryLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A line of a generated statement.</summary>
public sealed record StatutoryLineDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the parent line.</summary>
    public string? ParentCode { get; init; }

    /// <summary>Gets the sign towards the parent.</summary>
    public int Sign { get; init; }

    /// <summary>Gets the side.</summary>
    public string Side { get; init; } = string.Empty;

    /// <summary>Gets the position.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the depth.</summary>
    public int Level { get; init; }

    /// <summary>Gets a value indicating whether the line carries an amount of its own.</summary>
    public bool IsLeaf { get; init; }

    /// <summary>Gets a value indicating whether the line is computed.</summary>
    public bool IsTotal { get; init; }

    /// <summary>Gets a value indicating whether the line only holds rounding differences.</summary>
    public bool IsRounding { get; init; }

    /// <summary>Gets the taxonomy element.</summary>
    public string? XbrlElement { get; init; }

    /// <summary>Gets the rounded amount.</summary>
    public string Amount { get; init; } = "0.0000";

    /// <summary>Gets the amount before rounding.</summary>
    public string ExactAmount { get; init; } = "0.0000";

    /// <summary>Gets the amount of the comparative year.</summary>
    public string? ComparativeAmount { get; init; }

    /// <summary>Gets the translated label.</summary>
    public string Label { get; init; } = string.Empty;
}
