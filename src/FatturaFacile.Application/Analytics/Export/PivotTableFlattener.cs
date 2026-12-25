// <copyright file="PivotTableFlattener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>
/// Flattens a matrix: one column per row grouping, one per column header and value, and a total column. Pivot columns are
/// never additive, because the table already holds its own totals.
/// </summary>
public static class PivotTableFlattener
{
    private const string LabelColumn = "__label";

    /// <summary>Flattens a matrix.</summary>
    /// <param name="pivot">The matrix.</param>
    /// <param name="words">The translated captions.</param>
    /// <returns>The table.</returns>
    public static ExportTable Flatten(PivotResultDto pivot, ExportWords words)
    {
        ArgumentNullException.ThrowIfNull(pivot);
        ArgumentNullException.ThrowIfNull(words);
        var columns = pivot.RowDimensions
            .Select(d => new ExportColumn(d.Key, d.Label, ReportColumnDto.Dimension, d.Type))
            .ToList();
        if (columns.Count == 0)
        {
            columns.Add(new ExportColumn(LabelColumn, words.Total, ReportColumnDto.Dimension, SemanticFieldTypes.Text));
        }

        foreach (var header in pivot.ColumnHeaders)
        {
            columns.AddRange(pivot.Values.Select(v => new ExportColumn(
                Key(header.Index, v.Key),
                $"{v.Label} · {header.Label}",
                ReportColumnDto.Measure,
                Unit: Unit(v.Format))));
        }

        var withTotal = pivot.HasTotalColumn || pivot.ColumnHeaders.Count == 0;
        if (withTotal)
        {
            columns.AddRange(pivot.Values.Select(v => new ExportColumn(
                "t_" + v.Key,
                pivot.HasTotalColumn ? $"{v.Label} · {words.Total}" : v.Label,
                ReportColumnDto.Measure,
                Unit: Unit(v.Format))));
        }

        return new ExportTable(columns, [.. pivot.Rows.Select(r => Row(pivot, r, words))], pivot.Meta.Truncated);
    }

    private static string Key(int index, string value) => string.Create(CultureInfo.InvariantCulture, $"c{index}_{value}");

    private static string Unit(string format) => format switch
    {
        "currency" => MeasureUnits.Currency,
        "integer" => MeasureUnits.Count,
        "percentage" => MeasureUnits.Percent,
        _ => MeasureUnits.Quantity,
    };

    private static Dictionary<string, object?> Row(PivotResultDto pivot, PivotRowDto matrix, ExportWords words)
    {
        var row = new Dictionary<string, object?>(StringComparer.Ordinal);
        var keys = pivot.RowDimensions.Select(d => d.Key).ToList();
        for (var index = 0; index < keys.Count; index++)
        {
            row[keys[index]] = index < matrix.Keys.Count ? matrix.Keys[index] : null;
        }

        if (keys.Count == 0)
        {
            row[LabelColumn] = words.Total;
        }
        else if (string.Equals(matrix.Type, PivotRowDto.GrandTotal, StringComparison.Ordinal))
        {
            row[keys[0]] = words.GrandTotal;
        }
        else if (string.Equals(matrix.Type, PivotRowDto.Subtotal, StringComparison.Ordinal))
        {
            row[keys[Math.Min(matrix.Keys.Count, keys.Count - 1)]] = words.Subtotal;
        }

        for (var index = 0; index < matrix.Cells.Count; index++)
        {
            foreach (var value in pivot.Values)
            {
                row[Key(index, value.Key)] = matrix.Cells[index]?.Values.GetValueOrDefault(value.Key);
            }
        }

        foreach (var value in pivot.Values)
        {
            row["t_" + value.Key] = matrix.Total?.Values.GetValueOrDefault(value.Key);
        }

        return row;
    }
}
