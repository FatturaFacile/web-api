// <copyright file="RatioDefinitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A financial ratio of the screens.</summary>
public sealed record RatioDefinitionDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets IT, CH or ALL.</summary>
    public string Family { get; init; } = string.Empty;

    /// <summary>Gets percent, ratio or amount.</summary>
    public string Unit { get; init; } = string.Empty;

    /// <summary>Gets min or max.</summary>
    public string? Direction { get; init; }

    /// <summary>Gets the warning threshold.</summary>
    public string? WarningThreshold { get; init; }

    /// <summary>Gets the critical threshold.</summary>
    public string? CriticalThreshold { get; init; }

    /// <summary>Gets a value indicating whether it is a crisis indicator.</summary>
    public bool IsCrisisIndicator { get; init; }

    /// <summary>Gets the translated name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the translated description.</summary>
    public string Description { get; init; } = string.Empty;
}
