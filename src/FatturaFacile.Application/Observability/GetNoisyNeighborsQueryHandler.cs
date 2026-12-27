// <copyright file="GetNoisyNeighborsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetNoisyNeighborsQuery"/>.</summary>
/// <param name="samples">The samples.</param>
/// <param name="tenants">The companies.</param>
/// <param name="executor">The query executor.</param>
/// <param name="settings">The thresholds.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
public sealed class GetNoisyNeighborsQueryHandler(IRepository<EndpointSample> samples, IRepository<Tenant> tenants, IQueryExecutor executor, ProfilerSettingsStore settings, IDateTimeProvider clock, IOptions<ObservabilityOptions> options) : IRequestHandler<GetNoisyNeighborsQuery, IReadOnlyList<NoisyNeighborDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NoisyNeighborDto>> Handle(GetNoisyNeighborsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<NoisyNeighborDto>> HandleCoreAsync(GetNoisyNeighborsQuery request, CancellationToken cancellationToken)
    {
        var since = clock.UtcNow.AddHours(-request.Window.HoursOr(1));
        var rows = await executor.ToListAsync(
            samples.Query()
                .Where(s => s.TenantId != null && s.CapturedAt >= since)
                .GroupBy(s => s.TenantId)
                .Select(g => new { TenantId = g.Key, Requests = g.Count(), DbMs = g.Sum(s => s.DbTimeMs) })
                .OrderByDescending(g => g.DbMs),
            cancellationToken).ConfigureAwait(false);
        var total = rows.Sum(r => r.DbMs);
        var top = rows.Take(request.Window.RowLimit()).ToList();
        var ids = top.ConvertAll(r => r.TenantId!.Value);
        var names = (await tenants.ListAsync(t => ids.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Name);
        var threshold = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).AlertTenantSharePct;
        return
        [
            .. top.Select(r =>
            {
                var id = r.TenantId!.Value;
                var share = total > 0 ? Math.Round(r.DbMs * 100 / total, 2, MidpointRounding.ToEven) : 0;
                var flagged = share >= threshold && r.Requests >= options.Value.NoisyNeighborMinRequests;
                return new NoisyNeighborDto(id, names.GetValueOrDefault(id), r.Requests, Math.Round(r.DbMs, 2, MidpointRounding.ToEven), share, flagged);
            }),
        ];
    }
}
