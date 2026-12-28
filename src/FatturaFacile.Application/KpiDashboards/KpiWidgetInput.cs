// <copyright file="KpiWidgetInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A widget as sent.</summary>
public sealed record KpiWidgetInput
{
    /// <summary>Gets the indicator.</summary>
    public string? KpiCode { get; init; }

    /// <summary>Gets the visualisation.</summary>
    public string? WidgetType { get; init; }

    /// <summary>Gets the default comparison.</summary>
    public string? DefaultTimeComparison { get; init; }

    /// <summary>Gets the first column.</summary>
    public int? X { get; init; }

    /// <summary>Gets the first row.</summary>
    public int? Y { get; init; }

    /// <summary>Gets the width.</summary>
    public int? W { get; init; }

    /// <summary>Gets the height.</summary>
    public int? H { get; init; }

    /// <summary>Gets the widget thresholds as a JSON document.</summary>
    public string? ThresholdRulesJson { get; init; }

    /// <summary>Gets a value indicating whether the thresholds were something else than an object.</summary>
    public bool ThresholdRulesInvalid { get; init; }
}
