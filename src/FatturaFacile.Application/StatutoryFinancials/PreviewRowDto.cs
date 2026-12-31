// <copyright file="PreviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A line of the preview.</summary>
public sealed record PreviewRowDto
{
    /// <summary>Gets the line code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the depth.</summary>
    public int Level { get; init; }

    /// <summary>Gets a value indicating whether the line is a total.</summary>
    public bool IsTotal { get; init; }

    /// <summary>Gets a value indicating whether the line holds rounding differences.</summary>
    public bool IsRounding { get; init; }

    /// <summary>Gets the taxonomy element.</summary>
    public string? XbrlElement { get; init; }

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = "0.0000";

    /// <summary>Gets the amount of the comparative year.</summary>
    public string? ComparativeAmount { get; init; }
}
