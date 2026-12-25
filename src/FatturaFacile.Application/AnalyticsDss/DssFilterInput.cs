// <copyright file="DssFilterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The global filter exactly as it was sent; validated by <see cref="DssFilterInputValidator"/>.</summary>
public sealed record DssFilterInput
{
    /// <summary>Gets the legal entities.</summary>
    public IReadOnlyList<string> LegalEntityIds { get; init; } = [];

    /// <summary>Gets the cost centers.</summary>
    public IReadOnlyList<string> CostCenterIds { get; init; } = [];

    /// <summary>Gets the reporting currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the period preset.</summary>
    public string? PeriodPreset { get; init; }

    /// <summary>Gets the first day of a custom period.</summary>
    public string? DateFrom { get; init; }

    /// <summary>Gets the last day of a custom period.</summary>
    public string? DateTo { get; init; }

    /// <summary>Gets the comparison baseline.</summary>
    public string? ComparisonBaseline { get; init; }

    /// <summary>Gets the reference day of the presets.</summary>
    public string? AsOf { get; init; }
}
