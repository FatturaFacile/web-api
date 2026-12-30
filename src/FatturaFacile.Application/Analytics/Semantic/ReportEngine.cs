// <copyright file="ReportEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Runs checked specifications against the allow-listed sources.</summary>
/// <param name="catalog">The datasets.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ReportEngine(SemanticCatalog catalog, ITenantCalendar calendar)
{
    /// <summary>The most rows of a report.</summary>
    public const int MaxRows = 10_000;

    /// <summary>The most rows of a page.</summary>
    public const int MaxPerPage = 500;

    /// <summary>The default rows of a page.</summary>
    public const int DefaultPerPage = 50;

    /// <summary>The longest period in days.</summary>
    public const int MaxPeriodDays = 1830;

    /// <summary>The periods of a specification.</summary>
    /// <param name="spec">The specification.</param>
    /// <param name="today">Today.</param>
    /// <returns>The period and the one compared with.</returns>
    public static (PeriodWindow? Current, PeriodWindow? Comparison) Periods(ReportSpec spec, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(spec);
        if (spec.Period is not { } period)
        {
            return (null, null);
        }

        var current = period.Preset switch
        {
            null => new PeriodWindow(period.From!.Value, period.To!.Value),
            "last_month" => new PeriodWindow(new DateOnly(today.Year, today.Month, 1).AddMonths(-1), new DateOnly(today.Year, today.Month, 1).AddDays(-1)),
            "quarter_to_date" => new PeriodWindow(ReportAggregator.PeriodStart(today, "quarter"), today),
            "year_to_date" => new PeriodWindow(new DateOnly(today.Year, 1, 1), today),
            "last_30_days" => new PeriodWindow(today.AddDays(-29), today),
            "last_12_months" => new PeriodWindow(today.AddYears(-1).AddDays(1), today),
            _ => new PeriodWindow(new DateOnly(today.Year, today.Month, 1), today),
        };
        var length = current.To.DayNumber - current.From.DayNumber + 1;
        var comparison = spec.Compare switch
        {
            ReportSpec.ComparePreviousYear => new PeriodWindow(current.From.AddYears(-1), current.To.AddYears(-1)),
            ReportSpec.ComparePreviousPeriod => new PeriodWindow(current.From.AddDays(-length), current.From.AddDays(-1)),
            _ => null,
        };
        return (current, comparison);
    }

    /// <summary>Reads the rows of a dataset that pass the dimension filters.</summary>
    /// <param name="source">The source.</param>
    /// <param name="dataset">The restricted dataset.</param>
    /// <param name="spec">The specification.</param>
    /// <param name="window">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RowsAsync(
        ISemanticSource source,
        SemanticDataset dataset,
        ReportSpec spec,
        PeriodWindow? window,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(dataset);
        ArgumentNullException.ThrowIfNull(spec);
        return FilteredAsync(source, dataset, spec, window, cancellationToken);
    }

    /// <summary>Calculates a whole report.</summary>
    /// <param name="dataset">The dataset key.</param>
    /// <param name="spec">The specification.</param>
    /// <param name="locale">The language of the labels; <see langword="null"/> for the language of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<ReportTable> TableAsync(string dataset, ReportSpec spec, LocaleCode? locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(spec);
        return CalculateAsync(dataset, spec, locale, cancellationToken);
    }

    private static async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> FilteredAsync(
        ISemanticSource source,
        SemanticDataset dataset,
        ReportSpec spec,
        PeriodWindow? window,
        CancellationToken cancellationToken)
    {
        var rows = await source.LoadAsync(window, cancellationToken).ConfigureAwait(false);
        var filters = spec.Filters.Where(f => dataset.Dimension(f.Field) is not null).ToList();
        if (spec.FilterTree is { } tree)
        {
            filters.Add(tree);
        }

        return filters.Count == 0 ? rows : [.. rows.Where(r => filters.TrueForAll(f => FilterMatcher.Matches(f, dataset, r)))];
    }

    private static Dictionary<string, object?> Row(
        SemanticDataset dataset,
        ReportSpec spec,
        ReportGroup group,
        IReadOnlyDictionary<string, ReportGroup>? previous)
    {
        var row = new Dictionary<string, object?>(StringComparer.Ordinal);
        for (var index = 0; index < spec.Dimensions.Count; index++)
        {
            row[spec.Dimensions[index].Key] = ReportValues.Dimension(group.Keys[index]);
        }

        var before = previous?.GetValueOrDefault(ReportComparison.Key(group.Keys));
        foreach (var key in spec.Measures)
        {
            var unit = dataset.Measure(key)!.Unit;
            var value = group.Values[key];
            row[key] = ReportValues.Measure(value, unit);
            if (previous is not null)
            {
                ReportComparison.Fill(row, key, unit, value, before?.Values[key]);
            }
        }

        return row;
    }

    private async Task<ReportTable> CalculateAsync(string dataset, ReportSpec spec, LocaleCode? locale, CancellationToken cancellationToken)
    {
        var (source, restricted) = await catalog.ReadableAsync(dataset, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var (current, comparison) = Periods(spec, today);
        var rows = await RowsAsync(source, restricted, spec, current, cancellationToken).ConfigureAwait(false);
        var groups = ReportAggregator.Aggregate(restricted, spec, rows);
        var cap = Math.Min(spec.Limit ?? MaxRows, MaxRows);
        var previous = comparison is null
            ? null
            : ReportComparison.Index(
                restricted,
                spec,
                await RowsAsync(source, restricted, spec, comparison, cancellationToken).ConfigureAwait(false),
                current!);
        var localized = await catalog.LocalizeAsync(restricted, locale, cancellationToken).ConfigureAwait(false);
        var columns = await ColumnsAsync(localized, spec, locale, cancellationToken).ConfigureAwait(false);
        return new ReportTable(
            restricted.Key,
            columns,
            [.. groups.Take(cap).Select(g => Row(restricted, spec, g, previous))],
            spec.Limit is null && groups.Count > cap,
            cap,
            current,
            comparison);
    }

    private async Task<List<ReportColumnDto>> ColumnsAsync(
        SemanticDataset dataset,
        ReportSpec spec,
        LocaleCode? locale,
        CancellationToken cancellationToken)
    {
        var columns = spec.Dimensions
            .Select(d => (Dimension: dataset.Dimension(d.Key)!, d.Granularity))
            .Select(d => new ReportColumnDto(d.Dimension.Key, d.Dimension.Label, ReportColumnDto.Dimension, d.Dimension.Type, d.Granularity))
            .ToList();
        var compared = !string.Equals(spec.Compare, ReportSpec.CompareNone, StringComparison.Ordinal);
        foreach (var measure in spec.Measures.Select(key => dataset.Measure(key)!))
        {
            columns.Add(new ReportColumnDto(measure.Key, measure.Label, ReportColumnDto.Measure, Unit: measure.Unit, Additive: measure.IsAdditive));
            if (!compared)
            {
                continue;
            }

            foreach (var (suffix, word, fallback) in ReportComparison.Columns)
            {
                var text = await catalog.TextAsync("word." + word, fallback, locale, cancellationToken).ConfigureAwait(false);
                var unit = string.Equals(word, ReportComparison.ChangePercent, StringComparison.Ordinal) ? MeasureUnits.Percent : measure.Unit;
                columns.Add(new ReportColumnDto(measure.Key + suffix, $"{measure.Label} ({text})", ReportColumnDto.Comparison, Unit: unit));
            }
        }

        return columns;
    }
}
