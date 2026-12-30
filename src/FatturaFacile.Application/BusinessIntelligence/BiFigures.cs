// <copyright file="BiFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The figures of one group of rows: the base measures and the calculated measures derived from them.</summary>
/// <param name="plan">The plan of the query.</param>
public sealed class BiFigures(BiQueryPlan plan)
{
    private readonly Dictionary<string, FormulaNode> _trees =
        plan.Calculated.ToDictionary(m => m.Key, m => FormulaParser.Parse(m.Formula), StringComparer.Ordinal);

    /// <summary>Gets the figures of a group, the calculated ones rounded to their decimals.</summary>
    /// <param name="group">The group.</param>
    /// <returns>The values by measure key.</returns>
    public IReadOnlyDictionary<string, decimal?> Of(ReportGroup group)
    {
        ArgumentNullException.ThrowIfNull(group);
        var values = group.Values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
        var inputs = group.Values.ToDictionary(v => v.Key, v => (object?)v.Value, StringComparer.Ordinal);
        foreach (var measure in plan.Calculated)
        {
            var number = FormulaEvaluator.Number(FormulaEvaluator.Evaluate(_trees[measure.Key], inputs));
            values[measure.Key] = number is { } value ? Math.Round(value, measure.Scale, MidpointRounding.AwayFromZero) : null;
        }

        return values;
    }

    /// <summary>Formats a figure as the API sends it.</summary>
    /// <param name="key">The measure key.</param>
    /// <param name="value">The value.</param>
    /// <returns>A decimal string, a whole number for counts, or <see langword="null"/>.</returns>
    public object? Format(string key, decimal? value)
    {
        var calculated = plan.Calculated.FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.Ordinal));
        return calculated is null
            ? ReportValues.Measure(value, plan.Dataset.Measure(key)!.Unit)
            : Text(value, calculated.Scale);
    }

    /// <summary>Gets the figures of a comparison: the previous value, the change and the change in percent.</summary>
    /// <param name="row">The row to fill.</param>
    /// <param name="key">The measure key.</param>
    /// <param name="value">The current value.</param>
    /// <param name="past">The previous value.</param>
    public void Compare(IDictionary<string, object?> row, string key, decimal? value, decimal? past)
    {
        ArgumentNullException.ThrowIfNull(row);
        var calculated = plan.Calculated.FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.Ordinal));
        var scale = calculated?.Scale ?? MeasureUnits.Scale(plan.Dataset.Measure(key)!.Unit);
        decimal? rounded = value is { } v ? Math.Round(v, scale, MidpointRounding.AwayFromZero) : null;
        decimal? before = past is { } p ? Math.Round(p, scale, MidpointRounding.AwayFromZero) : null;
        var change = rounded - before;
        row[key + "__previous"] = Format(key, before);
        row[key + "__change"] = Format(key, change);
        row[key + "__change_percent"] = change is { } difference && before is { } basis && basis != 0m
            ? (difference * 100m / Math.Abs(basis)).ToString("F2", CultureInfo.InvariantCulture)
            : null;
    }

    private static object? Text(decimal? value, int scale) => value is { } number ? KpiAmounts.Text(number, scale) : null;
}
