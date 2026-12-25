// <copyright file="IndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>One ratio of a dossier.</summary>
public sealed record IndicatorDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets percent, ratio or amount.</summary>
    public string Unit { get; init; } = string.Empty;

    /// <summary>Gets the value; <see langword="null"/> when it cannot be computed.</summary>
    public string? Value { get; init; }

    /// <summary>Gets ok, warning, critical or n/a.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets min or max.</summary>
    public string? Direction { get; init; }

    /// <summary>Gets the warning threshold.</summary>
    public string? WarningThreshold { get; init; }

    /// <summary>Gets the critical threshold.</summary>
    public string? CriticalThreshold { get; init; }

    /// <summary>Gets a value indicating whether the ratio is a crisis indicator.</summary>
    public bool IsCrisisIndicator { get; init; }

    /// <summary>Gets the alert.</summary>
    public string? Message { get; init; }
}
