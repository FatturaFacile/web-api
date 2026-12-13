// <copyright file="GetScanOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="GetScanOverviewQuery"/>.
/// </summary>
/// <param name="events">The events.</param>
/// <param name="devices">The devices.</param>
/// <param name="logs">The offline ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class GetScanOverviewQueryHandler(
    IRepository<WmsScanEvent> events,
    IRepository<ScannerDevice> devices,
    IRepository<WmsScanSyncLog> logs,
    IDateTimeProvider clock)
    : IRequestHandler<GetScanOverviewQuery, ScanOverviewDto>
{
    private const int WindowHours = 24;

    /// <inheritdoc />
    public Task<ScanOverviewDto> Handle(GetScanOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScanOverviewDto> HandleCoreAsync(GetScanOverviewQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var since = now.AddHours(-WindowHours);
        Guid? warehouse = Guid.TryParse(request.WarehouseId, out var id) ? id : null;
        var rows = await events.ListAsync(e => e.ScannedAt >= since && (warehouse == null || e.WarehouseId == warehouse), cancellationToken).ConfigureAwait(false);
        var active = await devices.ListAsync(d => d.Status == WmsScannerStatuses.Active && (warehouse == null || d.WarehouseId == warehouse), cancellationToken).ConfigureAwait(false);
        var stale = now.AddMinutes(-WmsScanningDefaults.HeartbeatStaleMinutes);
        var errors = rows.Count(e => string.Equals(e.Signal, WmsScanSignals.Error, StringComparison.Ordinal));
        var latencies = rows.Where(e => e.LatencyMs != null).Select(e => e.LatencyMs!.Value).ToList();
        return new ScanOverviewDto(
            WindowHours,
            rows.Count,
            rows.Count(e => string.Equals(e.Signal, WmsScanSignals.Success, StringComparison.Ordinal)),
            rows.Count(e => string.Equals(e.Signal, WmsScanSignals.Warning, StringComparison.Ordinal)),
            errors,
            rows.Count > 0 ? Math.Round(errors * 100m / rows.Count, 1, MidpointRounding.AwayFromZero) : 0m,
            latencies.Count > 0 ? (int)Math.Round(latencies.Average(), MidpointRounding.AwayFromZero) : 0,
            rows.GroupBy(e => e.Workflow, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            active.Count,
            active.Count(d => d.LastHeartbeatAt >= stale),
            await logs.CountAsync(l => l.Status == WmsScanSyncStatuses.Conflict, cancellationToken).ConfigureAwait(false));
    }
}
