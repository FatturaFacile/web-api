// <copyright file="SearchTracesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="SearchTracesQuery"/>.</summary>
/// <param name="samples">The request samples.</param>
/// <param name="captures">The statement captures.</param>
/// <param name="errors">The technical errors.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SearchTracesQueryHandler(
    IRepository<EndpointSample> samples,
    IRepository<SlowQueryCapture> captures,
    IRepository<TechnicalErrorLog> errors,
    ITenantProvider tenants,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<SearchTracesQuery, TraceExplorerDto>
{
    private const int MaxQueries = 50;

    private const int MaxLogs = 100;

    /// <inheritdoc/>
    public Task<TraceExplorerDto> Handle(SearchTracesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<EndpointSample> Filter(IQueryable<EndpointSample> query, SearchTracesQuery request, DateTime? from, DateTime? to)
    {
        if (request.CorrelationId is { Length: > 0 } correlation)
        {
            query = query.Where(s => s.CorrelationId == correlation);
        }

        if (request.TraceId is { Length: > 0 } trace)
        {
            var wanted = trace.ToLowerInvariant();
            query = query.Where(s => s.TraceId == wanted);
        }

        if (Guid.TryParse(request.TenantId, out var tenant))
        {
            query = query.Where(s => s.TenantId == tenant);
        }

        if (request.Route is { Length: > 0 } route)
        {
            query = query.Where(s => s.Route.Contains(route));
        }

        if (request.Status is { Length: 3 } status)
        {
            var low = status.EndsWith("xx", StringComparison.Ordinal) ? (status[0] - '0') * 100 : int.Parse(status, CultureInfo.InvariantCulture);
            var high = status.EndsWith("xx", StringComparison.Ordinal) ? low + 99 : low;
            query = query.Where(s => s.StatusCode >= low && s.StatusCode <= high);
        }

        if (from is { } start)
        {
            query = query.Where(s => s.CapturedAt >= start);
        }

        if (to is { } end)
        {
            query = query.Where(s => s.CapturedAt <= end);
        }

        return query;
    }

    private async Task<TraceExplorerDto> HandleCoreAsync(SearchTracesQuery request, CancellationToken cancellationToken)
    {
        using var global = tenants.BeginGlobalScope();
        var from = SiemDates.Parse(request.From, endOfDay: false);
        var to = SiemDates.Parse(request.To, endOfDay: true);
        var found = await executor.ToListAsync(
            Filter(samples.Query(), request, from, to).OrderByDescending(s => s.CapturedAt).Take(NumberText.Or(request.Limit, 50)),
            cancellationToken).ConfigureAwait(false);

        var traces = found.Select(s => s.TraceId).OfType<string>().ToHashSet(StringComparer.Ordinal);
        if (request.TraceId is { Length: > 0 } wanted)
        {
            _ = traces.Add(wanted.ToLowerInvariant());
        }

        if (traces.Count == 0)
        {
            return new TraceExplorerDto(mapper.Map<List<TracedRequestDto>>(found), [], []);
        }

        var ids = traces.ToList();
        var queries = await executor.ToListAsync(
            captures.Query().Where(c => c.TraceId != null && ids.Contains(c.TraceId)).OrderByDescending(c => c.CapturedAt).Take(MaxQueries),
            cancellationToken).ConfigureAwait(false);
        var logs = await executor.ToListAsync(
            errors.Query().Where(e => e.TraceId != null && ids.Contains(e.TraceId)).OrderByDescending(e => e.OccurredAt).Take(MaxLogs),
            cancellationToken).ConfigureAwait(false);
        return new TraceExplorerDto(
            mapper.Map<List<TracedRequestDto>>(found),
            mapper.Map<List<TracedQueryDto>>(queries),
            mapper.Map<List<TracedLogDto>>(logs));
    }
}
