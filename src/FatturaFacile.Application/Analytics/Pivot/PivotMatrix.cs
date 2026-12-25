// <copyright file="PivotMatrix.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>Assembles the matrix of one request.</summary>
/// <param name="input">The request.</param>
/// <param name="rows">The filtered rows.</param>
internal sealed class PivotMatrix(PivotInput input, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
{
    private static readonly IReadOnlyDictionary<string, PivotLevelEntry> Nothing = new Dictionary<string, PivotLevelEntry>(StringComparer.Ordinal);

    private readonly int _rowCount = input.Pivot.Layout.Rows.Count;

    private readonly int _columnCount = input.Pivot.Layout.Columns.Count;

    private readonly IReadOnlyList<(CalculatedField Field, FormulaNode Tree)> _calculated =
        [.. input.Calculated.Select(f => (f, FormulaParser.Parse(f.Formula)))];

    private bool _truncated;

    /// <summary>Builds the matrix.</summary>
    /// <param name="maxCells">The most cells.</param>
    /// <param name="maxCategories">The most categories of the chart.</param>
    /// <returns>The matrix.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the matrix is too large.</exception>
    public PivotResultDto Build(int maxCells, int maxCategories)
    {
        var layout = input.Pivot.Layout;
        var detail = Level(_rowCount, withColumns: true);
        var headers = Distinct(detail.Values.Select(e => e.Column).Where(c => c.Count > 0));
        var tuples = Distinct(detail.Values.Select(e => e.Row));
        if ((long)tuples.Count * Math.Max(1, headers.Count) > maxCells)
        {
            throw AnalyticsErrors.PivotTooLarge();
        }

        var matrix = Matrix(detail, headers, tuples);
        var values = ValueColumns();
        return new PivotResultDto(
            Dimensions(0, _rowCount),
            Dimensions(_rowCount, _columnCount),
            values,
            [.. headers.Select((tuple, index) => new PivotColumnHeaderDto(index, tuple, Label(tuple)))],
            _columnCount > 0,
            matrix,
            input.Pivot.Chart.Enabled ? Chart(matrix, headers, values, maxCategories) : null,
            new PivotMetaDto(input.Dataset.Key, _truncated, layout));
    }

    private static List<IReadOnlyList<string?>> Distinct(IEnumerable<IReadOnlyList<string?>> tuples) =>
    [
        .. tuples.DistinctBy(t => Key(t, []), StringComparer.Ordinal).Order(NaturalTupleComparer.Instance),
    ];

    private static string Key(IReadOnlyList<string?> row, IReadOnlyList<string?> column) =>
        JsonSerializer.Serialize(new[] { row, column });

    private static string Label(IReadOnlyList<string?> tuple) => string.Join(" / ", tuple.Select(p => string.IsNullOrEmpty(p) ? "-" : p));

    private static string? Text(object? value) => value switch
    {
        null => null,
        bool flag => flag ? "true" : "false",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture),
    };

    private static bool Matches(FormattingRule rule, decimal value)
    {
        var compare = value.CompareTo(decimal.Parse(rule.Value, CultureInfo.InvariantCulture));
        return rule.Operator switch
        {
            "gt" => compare > 0,
            "gte" => compare >= 0,
            "lt" => compare < 0,
            "lte" => compare <= 0,
            "eq" => compare == 0,
            "neq" => compare != 0,
            _ => compare >= 0 && value <= decimal.Parse(rule.Value2!, CultureInfo.InvariantCulture),
        };
    }

    private List<(int Depth, IReadOnlyList<string?> Tuple, string Type)> Ordered(List<IReadOnlyList<string?>> tuples)
    {
        var result = new List<(int Depth, IReadOnlyList<string?> Tuple, string Type)>();
        IReadOnlyList<string?>? previous = null;
        var subtotals = input.Pivot.Layout.Subtotals && _rowCount >= 2;
        foreach (var tuple in tuples)
        {
            if (subtotals && previous is not null)
            {
                Close(result, previous, tuple);
            }

            result.Add((tuple.Count, tuple, PivotRowDto.Data));
            previous = tuple;
        }

        if (subtotals && previous is not null)
        {
            Close(result, previous, next: null);
        }

        return result;
    }

    private void Close(List<(int Depth, IReadOnlyList<string?> Tuple, string Type)> result, IReadOnlyList<string?> previous, IReadOnlyList<string?>? next)
    {
        for (var depth = _rowCount - 1; depth >= 1; depth--)
        {
            if (next is null || !previous.Take(depth).SequenceEqual(next.Take(depth), StringComparer.Ordinal))
            {
                result.Add((depth, [.. previous.Take(depth)], PivotRowDto.Subtotal));
            }
        }
    }

    private List<PivotRowDto> Matrix(
        IReadOnlyDictionary<string, PivotLevelEntry> detail,
        List<IReadOnlyList<string?>> headers,
        List<IReadOnlyList<string?>> tuples)
    {
        var levels = new Dictionary<int, (IReadOnlyDictionary<string, PivotLevelEntry> Cells, IReadOnlyDictionary<string, PivotLevelEntry> Totals)>
        {
            [_rowCount] = (detail, _columnCount > 0 ? Level(_rowCount, withColumns: false) : detail),
        };
        var result = new List<PivotRowDto>();
        var entries = Ordered(tuples);
        if (_rowCount > 0 && input.Pivot.Layout.GrandTotals)
        {
            entries.Add((0, [], PivotRowDto.GrandTotal));
        }

        foreach (var (depth, tuple, type) in entries)
        {
            if (!levels.TryGetValue(depth, out var level))
            {
                var own = Level(depth, withColumns: true);
                level = (own, _columnCount > 0 ? Level(depth, withColumns: false) : own);
                levels[depth] = level;
            }

            var (cells, totals) = level;
            result.Add(new PivotRowDto(
                type,
                depth,
                tuple,
                Label(tuple),
                _columnCount > 0 ? [.. headers.Select(h => Cell(cells, tuple, h))] : [],
                Cell(totals, tuple, [])));
        }

        return result;
    }

    private IReadOnlyDictionary<string, PivotLevelEntry> Level(int depth, bool withColumns)
    {
        IReadOnlyList<SpecDimension> dimensions =
            [.. input.Spec.Dimensions.Take(depth), .. withColumns ? input.Spec.Dimensions.Skip(_rowCount) : []];
        var spec = input.Spec with { Dimensions = dimensions, Sort = [], Limit = null, Compare = ReportSpec.CompareNone };
        var groups = ReportAggregator.Aggregate(input.Dataset, spec, rows);
        _truncated |= groups.Count > ReportEngine.MaxRows;
        if (groups.Count == 0)
        {
            return Nothing;
        }

        var result = new Dictionary<string, PivotLevelEntry>(StringComparer.Ordinal);
        foreach (var group in groups.Take(ReportEngine.MaxRows))
        {
            var tuple = group.Keys.Select(k => Text(ReportValues.Dimension(k))).ToList();
            var entry = new PivotLevelEntry(
                [.. tuple.Take(depth)],
                [.. tuple.Skip(depth)],
                input.Spec.Measures.ToDictionary(
                    m => m,
                    m => ReportValues.Measure(group.Values[m], input.Dataset.Measure(m)!.Unit),
                    StringComparer.Ordinal));
            result[Key(entry.Row, entry.Column)] = entry;
        }

        return result;
    }

    private PivotCellDto? Cell(IReadOnlyDictionary<string, PivotLevelEntry> level, IReadOnlyList<string?> row, IReadOnlyList<string?> column)
    {
        if (!level.TryGetValue(Key(row, column), out var entry))
        {
            return null;
        }

        var values = new Dictionary<string, object?>(entry.Values, StringComparer.Ordinal);
        foreach (var (field, tree) in _calculated)
        {
            values[field.Key] = FormulaEvaluator.Evaluate(tree, values);
        }

        var styles = new Dictionary<string, PivotStyleDto>(StringComparer.Ordinal);
        foreach (var rule in input.Pivot.Formatting)
        {
            if (FormulaEvaluator.Number(Text(values.GetValueOrDefault(rule.Target))) is { } value && Matches(rule, value))
            {
                styles[rule.Target] = new PivotStyleDto(rule.Background, rule.Text);
            }
        }

        return new PivotCellDto(values, styles);
    }

    private List<PivotValueColumnDto> ValueColumns()
    {
        var columns = input.Spec.Measures
            .Select(key => input.Dataset.Measure(key)!)
            .Select(m => new PivotValueColumnDto(m.Key, m.Label, m.Unit, Format(m.Unit), Calculated: false))
            .ToList();
        columns.AddRange(input.Calculated.Select(f => new PivotValueColumnDto(f.Key, f.Label, "number", f.Format, Calculated: true, f.Formula)));
        return columns;

        static string Format(string unit) => unit switch
        {
            MeasureUnits.Currency => "currency",
            MeasureUnits.Count => "integer",
            MeasureUnits.Percent => "percentage",
            _ => "number",
        };
    }

    private List<PivotDimensionColumnDto> Dimensions(int skip, int take) =>
    [
        .. input.Spec.Dimensions.Skip(skip).Take(take).Select(d =>
        {
            var dimension = input.Dataset.Dimension(d.Key)!;
            return new PivotDimensionColumnDto(d.Key, dimension.Label, dimension.Type, d.Granularity);
        }),
    ];

    private PivotChartDto Chart(
        List<PivotRowDto> matrix,
        List<IReadOnlyList<string?>> headers,
        List<PivotValueColumnDto> values,
        int maxCategories)
    {
        var config = input.Pivot.Chart;
        var selected = config.Series.Count == 0 ? values.ConvertAll(v => v.Key) : [.. config.Series];
        var labels = values.ToDictionary(v => v.Key, v => v.Label, StringComparer.Ordinal);
        var detail = matrix.Where(r => string.Equals(r.Type, PivotRowDto.Data, StringComparison.Ordinal)).ToList();
        var columnKeys = input.Spec.Dimensions.Skip(_rowCount).Select(d => d.Key);
        var series = new List<PivotSeriesDto>();
        List<string> categories;
        if (config.XAxis is { } axis && columnKeys.Contains(axis, StringComparer.Ordinal) && headers.Count > 0)
        {
            categories = [.. headers.Select(Label)];
            series.AddRange(detail.Take(maxCategories).SelectMany(row => selected.Select(key =>
                new PivotSeriesDto($"{labels[key]} · {row.Label}", [.. row.Cells.Select(c => c?.Values.GetValueOrDefault(key))]))));
        }
        else
        {
            detail = [.. detail.Take(maxCategories)];
            categories = [.. detail.Select(r => r.Label)];
            foreach (var key in selected)
            {
                if (headers.Count == 0)
                {
                    series.Add(new PivotSeriesDto(labels[key], [.. detail.Select(r => r.Total?.Values.GetValueOrDefault(key))]));
                    continue;
                }

                series.AddRange(headers.Select((header, index) =>
                    new PivotSeriesDto($"{labels[key]} · {Label(header)}", [.. detail.Select(r => r.Cells[index]?.Values.GetValueOrDefault(key))])));
            }
        }

        return new PivotChartDto(config.ChartType, categories, series, config.ShowLegend, config.ShowDataLabels);
    }
}
