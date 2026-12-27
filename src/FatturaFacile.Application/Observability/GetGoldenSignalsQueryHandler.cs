// <copyright file="GetGoldenSignalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetGoldenSignalsQuery"/>.</summary>
/// <param name="calculator">The figures.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="clock">The clock.</param>
public sealed class GetGoldenSignalsQueryHandler(WindowStatsCalculator calculator, IRepository<AlertIncident> incidents, IDateTimeProvider clock)
    : IRequestHandler<GetGoldenSignalsQuery, GoldenSignalsDto>
{
    /// <inheritdoc/>
    public Task<GoldenSignalsDto> Handle(GetGoldenSignalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoldenSignalsDto> HandleCoreAsync(GetGoldenSignalsQuery request, CancellationToken cancellationToken)
    {
        var window = NumberText.Or(request.WindowMinutes, 60);
        var points = NumberText.Or(request.Points, 30);
        var step = Math.Max(1, window / points);
        var now = clock.UtcNow;
        var rows = await calculator.SnapshotsAsync(window, cancellationToken).ConfigureAwait(false);
        var stats = WindowStatsCalculator.Aggregate(rows);
        var series = rows
            .GroupBy(r => (int)((now - r.RecordedAt).TotalMinutes / step))
            .Where(g => g.Key < points)
            .OrderByDescending(g => g.Key)
            .Select(g =>
            {
                var slice = WindowStatsCalculator.Aggregate([.. g]);
                return new SignalPointDto
                {
                    At = now.AddMinutes(-g.Key * step),
                    RequestsPerSecond = slice.RequestsPerSecond,
                    ErrorRatePercent = slice.ErrorRatePercent,
                    P50Ms = slice.P50Ms,
                    P95Ms = slice.P95Ms,
                    P99Ms = slice.P99Ms,
                    DbSaturationPercent = slice.DbSaturationPercent,
                };
            })
            .ToList();
        var open = await incidents.ListAsync(i => i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        int Count(string severity) => open.Count(i => string.Equals(i.Severity, severity, StringComparison.Ordinal));
        return new GoldenSignalsDto
        {
            WindowMinutes = window,
            GeneratedAt = now,
            HasData = stats.HasData,
            Current = stats,
            Series = series,
            OpenIncidents = new OpenIncidentsDto(Count(AlertSeverities.Info), Count(AlertSeverities.Warning), Count(AlertSeverities.Critical)),
            LastSnapshotAt = rows.Count == 0 ? null : rows.Max(r => r.RecordedAt),
        };
    }
}
