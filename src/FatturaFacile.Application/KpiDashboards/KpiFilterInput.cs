// <copyright file="KpiFilterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The global filter bar as received.</summary>
public sealed record KpiFilterInput
{
    /// <summary>Gets the period preset.</summary>
    public string? Preset { get; init; }

    /// <summary>Gets the first day of a custom period.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day of a custom period.</summary>
    public string? To { get; init; }

    /// <summary>Gets the comparison.</summary>
    public string? Comparison { get; init; }

    /// <summary>Gets the legal entities.</summary>
    public IReadOnlyList<string> CompanyIds { get; init; } = [];

    /// <summary>Gets the cost centers.</summary>
    public IReadOnlyList<string> CostCenterIds { get; init; } = [];

    /// <summary>Gets the display currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the intercompany elimination toggle.</summary>
    public string? Eliminations { get; init; }
}
