// <copyright file="SloCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Observability;

/// <summary>
/// Availability and latency of the core components against their objectives. The API and the authentication come from the
/// request counts, the database from its probe, electronic invoicing from the probes of the SDI connector; the background
/// workers have no job counts and report no data.
/// </summary>
/// <param name="objectives">The stored objectives.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="checks">The connector probes.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SloCalculator(
    IRepository<SloObjective> objectives,
    IRepository<MetricSnapshot> snapshots,
    IRepository<ConnectorCheck> checks,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IMapper mapper)
{
    private const string Sdi = "sdi";

    /// <summary>The objective of a component when none is stored.</summary>
    /// <param name="component">The component.</param>
    /// <returns>The objective.</returns>
    public static SloObjectiveDto Default(string component)
    {
        var (availability, latency, compliance) = component switch
        {
            StatusComponents.ElectronicInvoicing => (99.5, 3000, 90d),
            StatusComponents.Authentication => (99.95, 400, 95d),
            StatusComponents.BackgroundWorkers => (99d, 5000, 90d),
            StatusComponents.Database => (99.95, 100, 95d),
            _ => (99.9, 500, 95d),
        };
        return new SloObjectiveDto
        {
            Component = component,
            AvailabilityTarget = availability,
            LatencyTargetMs = latency,
            LatencyComplianceTarget = compliance,
            WindowDays = 30,
        };
    }

    /// <summary>The report of some components.</summary>
    /// <param name="components">The components.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reports, in the order asked.</returns>
    public Task<IReadOnlyList<SloReportDto>> ReportAsync(IReadOnlyList<string> components, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(components);
        return ReportCoreAsync(components, cancellationToken);
    }

    /// <summary>The availability of every component with data since an instant, with the default latency objectives.</summary>
    /// <param name="since">The start (UTC).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Percent by component; components without data are absent.</returns>
    public async Task<IReadOnlyDictionary<string, double>> AvailabilitySinceAsync(DateTime since, CancellationToken cancellationToken)
    {
        var (rows, probes) = await MeasurementsAsync(since, cancellationToken).ConfigureAwait(false);
        var measured = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var component in StatusComponents.All)
        {
            if (Round(Measure(Default(component), rows, probes).Availability) is { } availability)
            {
                measured[component] = availability;
            }
        }

        return measured;
    }

    private static double? Ratio(long total, long errors, int rows) => (rows, total) switch
    {
        (0, _) => null,
        (_, 0) => 100,
        _ => (total - Math.Min(errors, total)) * 100d / total,
    };

    private static double? Round(double? value) => value is { } number ? Math.Round(number, 3, MidpointRounding.ToEven) : null;

    private static (double? Availability, double? Latency) Measure(SloObjectiveDto objective, List<SloRow> rows, List<SloProbe> probes)
    {
        switch (objective.Component)
        {
            case StatusComponents.CoreApi:
            case StatusComponents.Authentication:
                var auth = string.Equals(objective.Component, StatusComponents.Authentication, StringComparison.Ordinal);
                var buckets = WindowStatsCalculator.Buckets(rows.Select(r => r.Buckets));
                return (
                    Ratio(rows.Sum(r => auth ? r.AuthRequests : r.Requests), rows.Sum(r => auth ? r.AuthErrors : r.Errors), rows.Count),
                    LatencyHistogram.PercentWithin(buckets, objective.LatencyTargetMs));
            case StatusComponents.Database:
                return (rows.Count == 0 ? null : rows.Count(r => r.DbHealthy) * 100d / rows.Count, null);
            case StatusComponents.ElectronicInvoicing:
                var answered = probes.Where(p => p.Ok).ToList();
                return (
                    probes.Count == 0 ? null : answered.Count * 100d / probes.Count,
                    answered.Count == 0 ? null : answered.Count(p => p.LatencyMs <= objective.LatencyTargetMs) * 100d / answered.Count);
            default:
                return (null, null);
        }
    }

    private static SloReportDto Evaluate(SloObjectiveDto objective, List<SloRow> rows, List<SloProbe> probes)
    {
        var (availability, latency) = Measure(objective, rows, probes);
        var allowed = Math.Max(0.0001, 100 - objective.AvailabilityTarget);
        var consumed = availability is { } measured ? Math.Max(0, 100 - measured) : 0;
        var remaining = Math.Max(0, (1 - (consumed / allowed)) * 100);
        var total = objective.WindowDays * 1440 * (allowed / 100);
        var status = availability switch
        {
            null => "no_data",
            { } value when value < objective.AvailabilityTarget => "breached",
            _ => remaining < 25 ? "at_risk" : "meeting",
        };
        return new SloReportDto
        {
            Component = objective.Component,
            Objective = objective,
            AvailabilityPercent = Round(availability),
            LatencyCompliancePercent = Round(latency),
            LatencyMet = latency is { } share ? share >= objective.LatencyComplianceTarget : null,
            ErrorBudget = new ErrorBudgetDto(
                Math.Round(allowed, 4, MidpointRounding.ToEven),
                Math.Round(Math.Min(consumed, 100), 4, MidpointRounding.ToEven),
                Math.Round(remaining, 2, MidpointRounding.ToEven),
                Math.Round(total * remaining / 100, 1, MidpointRounding.ToEven),
                Math.Round(total, 1, MidpointRounding.ToEven)),
            Status = status,
        };
    }

    private async Task<IReadOnlyList<SloReportDto>> ReportCoreAsync(IReadOnlyList<string> components, CancellationToken cancellationToken)
    {
        var stored = await objectives.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = components
            .Select(c => stored.FirstOrDefault(o => string.Equals(o.Component, c, StringComparison.Ordinal)) is { } row ? mapper.Map<SloObjectiveDto>(row) : Default(c))
            .ToList();
        var now = clock.UtcNow;
        var since = now.AddDays(-wanted.Max(o => o.WindowDays));
        var (rows, probes) = await MeasurementsAsync(since, cancellationToken).ConfigureAwait(false);
        return
        [
            .. wanted.Select(o =>
            {
                var from = now.AddDays(-o.WindowDays);
                return Evaluate(o, [.. rows.Where(r => r.RecordedAt > from)], [.. probes.Where(p => p.CheckedAt > from)]);
            }),
        ];
    }

    private async Task<(List<SloRow> Rows, List<SloProbe> Probes)> MeasurementsAsync(DateTime since, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(
            snapshots.Query()
                .Where(s => s.RecordedAt > since)
                .Select(s => new SloRow(s.RecordedAt, s.Requests, s.Errors, s.AuthRequests, s.AuthErrors, s.DurationBucketsJson, s.DbHealthy)),
            cancellationToken).ConfigureAwait(false);
        var probes = await executor.ToListAsync(
            checks.Query()
                .Where(c => c.ConnectorKey == Sdi && c.CheckedAt > since)
                .Select(c => new SloProbe(c.CheckedAt, c.Ok, c.LatencyMs)),
            cancellationToken).ConfigureAwait(false);
        return ([.. rows], [.. probes]);
    }

    private sealed record SloRow(DateTime RecordedAt, long Requests, long Errors, long AuthRequests, long AuthErrors, string Buckets, bool DbHealthy);

    private sealed record SloProbe(DateTime CheckedAt, bool Ok, int? LatencyMs);
}
