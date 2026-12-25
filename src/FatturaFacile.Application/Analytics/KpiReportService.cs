// <copyright file="KpiReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Builds the KPI report, live or from the daily snapshots.</summary>
/// <param name="catalog">The indicators.</param>
/// <param name="snapshots">The snapshots.</param>
public sealed class KpiReportService(KpiCatalog catalog, IRepository<KpiSnapshot> snapshots)
{
    private const string Forbidden = "forbidden";

    private const string NotComparable = "snapshot_not_comparable";

    /// <summary>Calculates indicators now.</summary>
    /// <param name="keys">The keys; empty for every indicator.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<KpiReportDto> LiveAsync(IReadOnlyList<string> keys, ReportPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildLiveAsync(keys, period, cancellationToken);
    }

    /// <summary>Reads indicators from the latest snapshot up to the end of the period, live where there is none.</summary>
    /// <param name="keys">The keys; empty for every indicator.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<KpiReportDto> FromSnapshotsAsync(IReadOnlyList<string> keys, ReportPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildFromSnapshotsAsync(keys, period, cancellationToken);
    }

    private static IReadOnlyList<string> Requested(IReadOnlyList<string> keys) =>
        keys is { Count: > 0 } ? [.. keys.Distinct(StringComparer.Ordinal)] : AnalyticsVocabulary.Kpis;

    private static KpiEntryDto Describe(IKpiCalculator calculator) =>
        new() { Key = calculator.Key, Label = calculator.Label, Unit = calculator.Unit, Kind = calculator.Kind };

    private static Dictionary<string, object?>? Details(string? json) =>
        json is null ? null : JsonSerializer.Deserialize<Dictionary<string, object?>>(json);

    private static KpiEntryDto WithChange(KpiEntryDto entry, KpiComparisonDto comparison)
    {
        var compared = entry with { Comparison = comparison };
        if (entry.Value is null || comparison.Value is null)
        {
            return compared;
        }

        var previous = decimal.Parse(comparison.Value, CultureInfo.InvariantCulture);
        var change = decimal.Parse(entry.Value, CultureInfo.InvariantCulture) - previous;
        return compared with
        {
            Change = KpiAmounts.Text(change, string.Equals(entry.Unit, AnalyticsVocabulary.UnitCount, StringComparison.Ordinal) ? 0 : 2),
            ChangePercent = KpiAmounts.Percent(change, previous),
        };
    }

    private async Task<KpiReportDto> BuildLiveAsync(IReadOnlyList<string> keys, ReportPeriod period, CancellationToken cancellationToken)
    {
        var comparison = period.Comparison();
        var entries = new List<KpiEntryDto>();
        foreach (var key in Requested(keys))
        {
            entries.Add(await EntryAsync(catalog.Get(key), period, comparison, cancellationToken).ConfigureAwait(false));
        }

        return new KpiReportDto(period.ToDto(), comparison?.ToDto(), entries);
    }

    private async Task<KpiReportDto> BuildFromSnapshotsAsync(IReadOnlyList<string> keys, ReportPeriod period, CancellationToken cancellationToken)
    {
        var comparison = period.Comparison();
        var entries = new List<KpiEntryDto>();
        PeriodDto? snapshotPeriod = null;
        PeriodDto? comparisonPeriod = null;
        foreach (var key in Requested(keys))
        {
            var calculator = catalog.Get(key);
            var snapshot = AnalyticsVocabulary.SnapshotKpis.Contains(key, StringComparer.Ordinal)
                && await catalog.CanReadAsync(calculator, cancellationToken).ConfigureAwait(false)
                    ? await LatestAsync(key, period.To, cancellationToken).ConfigureAwait(false)
                    : null;
            if (snapshot is null)
            {
                var live = await EntryAsync(calculator, period, comparison, cancellationToken).ConfigureAwait(false);
                entries.Add(live with { Source = AnalyticsVocabulary.SourceLive });
                continue;
            }

            snapshotPeriod ??= new PeriodDto(snapshot.PeriodFrom, snapshot.PeriodTo);
            var entry = Describe(calculator) with
            {
                Value = snapshot.Value,
                Details = Details(snapshot.DetailsJson),
                Source = AnalyticsVocabulary.SourceSnapshot,
                SnapshotDate = snapshot.SnapshotDate,
            };
            if (!string.Equals(period.Compare, AnalyticsVocabulary.CompareNone, StringComparison.Ordinal))
            {
                if (string.Equals(calculator.Kind, AnalyticsVocabulary.KindSnapshot, StringComparison.Ordinal))
                {
                    entry = entry with { Reason = NotComparable };
                }
                else
                {
                    var earlier = string.Equals(period.Compare, AnalyticsVocabulary.ComparePreviousYear, StringComparison.Ordinal)
                        ? snapshot.SnapshotDate.AddYears(-1)
                        : snapshot.SnapshotDate.AddMonths(-1);
                    var found = await snapshots.ListAsync(s => s.KpiKey == key && s.SnapshotDate == earlier, cancellationToken).ConfigureAwait(false);
                    if (found.Count > 0)
                    {
                        var before = found[0];
                        var beforePeriod = new PeriodDto(before.PeriodFrom, before.PeriodTo);
                        comparisonPeriod ??= beforePeriod;
                        entry = WithChange(entry, new KpiComparisonDto(beforePeriod, before.Value, Details(before.DetailsJson)));
                    }
                }
            }

            entries.Add(entry);
        }

        return new KpiReportDto(snapshotPeriod ?? period.ToDto(), comparisonPeriod, entries);
    }

    private async Task<KpiEntryDto> EntryAsync(IKpiCalculator calculator, ReportPeriod period, ReportPeriod? comparison, CancellationToken cancellationToken)
    {
        var entry = Describe(calculator);
        if (!await catalog.CanReadAsync(calculator, cancellationToken).ConfigureAwait(false))
        {
            return entry with { Available = false, Reason = Forbidden };
        }

        var current = await calculator.CalculateAsync(period, cancellationToken).ConfigureAwait(false);
        entry = entry with { Value = current.Value, Details = current.Details };
        if (comparison is null)
        {
            return entry;
        }

        if (string.Equals(calculator.Kind, AnalyticsVocabulary.KindSnapshot, StringComparison.Ordinal))
        {
            return entry with { Reason = NotComparable };
        }

        var previous = await calculator.CalculateAsync(comparison, cancellationToken).ConfigureAwait(false);
        return WithChange(entry, new KpiComparisonDto(comparison.ToDto(), previous.Value, previous.Details));
    }

    private async Task<KpiSnapshot?> LatestAsync(string key, DateOnly upTo, CancellationToken cancellationToken)
    {
        // The window keeps the query small; a dashboard never wants a snapshot older than a year.
        var floor = upTo.AddDays(-ReportPeriod.MaxDays);
        var found = await snapshots
            .ListAsync(s => s.KpiKey == key && s.SnapshotDate <= upTo && s.SnapshotDate >= floor, cancellationToken)
            .ConfigureAwait(false);
        return found.MaxBy(s => s.SnapshotDate);
    }
}
