// <copyright file="GetSlowEndpointsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetSlowEndpointsQuery"/>.</summary>
/// <param name="samples">The samples.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSlowEndpointsQueryHandler(IRepository<EndpointSample> samples, IQueryExecutor executor, IDateTimeProvider clock) : IRequestHandler<GetSlowEndpointsQuery, IReadOnlyList<SlowEndpointDto>>
{
    private const int MaxSamplesPerRoute = 20_000;

    /// <inheritdoc/>
    public Task<IReadOnlyList<SlowEndpointDto>> Handle(GetSlowEndpointsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static double Percentile(List<double> ordered, int rankPercent)
    {
        var rank = (int)Math.Ceiling(rankPercent / 100d * ordered.Count);
        return ordered.Count == 0 ? 0 : Math.Round(ordered[Math.Clamp(rank - 1, 0, ordered.Count - 1)], 2, MidpointRounding.ToEven);
    }

    private async Task<IReadOnlyList<SlowEndpointDto>> HandleCoreAsync(GetSlowEndpointsQuery request, CancellationToken cancellationToken)
    {
        var since = clock.UtcNow.AddHours(-request.Window.HoursOr(24));
        var limit = request.Window.RowLimit();
        var recent = samples.Query().Where(s => s.CapturedAt >= since);
        var routes = await executor.ToListAsync(
            recent.GroupBy(s => new { s.Method, s.Route })
                .Select(g => new
                {
                    g.Key.Method,
                    g.Key.Route,
                    Requests = g.Count(),
                    Average = g.Average(s => s.DurationMs),
                    Queries = g.Average(s => (double)s.DbQueryCount),
                    DbMs = g.Average(s => s.DbTimeMs),
                    Errors = g.Sum(s => s.StatusCode >= 500 ? 1 : 0),
                })
                .OrderByDescending(g => g.Average)
                .Take(Math.Max(60, limit * 3)),
            cancellationToken).ConfigureAwait(false);
        var result = new List<SlowEndpointDto>(routes.Count);
        foreach (var route in routes)
        {
            var same = recent.Where(s => s.Method == route.Method && s.Route == route.Route);
            var durations = await executor.ToListAsync(same.OrderByDescending(s => s.CapturedAt).Take(MaxSamplesPerRoute).Select(s => s.DurationMs), cancellationToken).ConfigureAwait(false);
            var slowest = await executor.ToListAsync(same.Where(s => s.TraceId != null).OrderByDescending(s => s.DurationMs).Take(1).Select(s => s.TraceId), cancellationToken).ConfigureAwait(false);
            var ordered = durations.Order().ToList();
            result.Add(new SlowEndpointDto
            {
                Method = route.Method,
                Route = route.Route,
                Requests = route.Requests,
                AvgMs = Math.Round(route.Average, 2, MidpointRounding.ToEven),
                P50Ms = Percentile(ordered, 50),
                P95Ms = Percentile(ordered, 95),
                P99Ms = Percentile(ordered, 99),
                AvgDbQueries = Math.Round(route.Queries, 2, MidpointRounding.ToEven),
                AvgDbMs = Math.Round(route.DbMs, 2, MidpointRounding.ToEven),
                ErrorRate = Math.Round(route.Errors * 100d / route.Requests, 2, MidpointRounding.ToEven),
                LastTraceId = slowest.Count > 0 ? slowest[0] : null,
            });
        }

        return [.. result.OrderByDescending(r => r.P95Ms).Take(limit)];
    }
}
