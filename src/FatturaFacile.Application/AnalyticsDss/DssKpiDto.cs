// <copyright file="DssKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>An indicator of the balanced scorecard.</summary>
public sealed record DssKpiDto
{
    /// <summary>Gets the indicator.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the group.</summary>
    public string Group { get; init; } = string.Empty;

    /// <summary>Gets the unit.</summary>
    public string Unit { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether there is data.</summary>
    public bool Available { get; init; }

    /// <summary>Gets the value.</summary>
    public decimal? Value { get; init; }

    /// <summary>Gets the value of the baseline.</summary>
    public decimal? ComparisonValue { get; init; }

    /// <summary>Gets the change.</summary>
    public decimal? Delta { get; init; }

    /// <summary>Gets the change in percent.</summary>
    public decimal? DeltaPct { get; init; }

    /// <summary>Gets a value indicating whether the change is an improvement.</summary>
    public bool? Favorable { get; init; }

    /// <summary>Gets the monthly values.</summary>
    public IReadOnlyList<decimal> Sparkline { get; init; } = [];

    /// <summary>Gets the target; no targets are stored yet.</summary>
    public decimal? Target { get; init; }

    /// <summary>Builds an indicator.</summary>
    /// <param name="group">The group.</param>
    /// <param name="key">The indicator.</param>
    /// <param name="unit">The unit.</param>
    /// <param name="value">The value.</param>
    /// <returns>The indicator without comparison.</returns>
    public static DssKpiDto Of(string group, string key, string unit, decimal? value) =>
        new() { Group = group, Key = key, Unit = unit, Available = value is not null, Value = value is { } v ? Round(v) : null };

    /// <summary>Compares the indicator with a baseline.</summary>
    /// <param name="comparison">The baseline value.</param>
    /// <param name="lowerIsBetter">Whether a decrease is an improvement.</param>
    /// <returns>The compared indicator.</returns>
    public DssKpiDto Against(decimal? comparison, bool lowerIsBetter = false)
    {
        decimal? delta = Value is { } value && comparison is { } other ? Round(value - other) : null;
        bool? favorable = null;
        if (delta is { } change)
        {
            favorable = lowerIsBetter ? change <= 0m : change >= 0m;
        }

        return this with
        {
            ComparisonValue = comparison is { } c ? Round(c) : null,
            Delta = delta,
            DeltaPct = delta is { } d && comparison is { } b && b != 0m ? Math.Round(d / Math.Abs(b) * 100m, 2, MidpointRounding.AwayFromZero) : null,
            Favorable = favorable,
        };
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
