// <copyright file="VlmPickDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// Sends the stops of a pick task that sit in a zone served by a vertical lift to that lift, one tray request per stop (Laravel
/// "VlmPickDispatcher"). The tray is the bin of the stop: its code is the tray code the gateway knows. A stop that already has an
/// open or completed request is not sent again, so starting a task twice, or dispatching it by hand after it started, is harmless.
/// </summary>
/// <param name="lines">The stops.</param>
/// <param name="trays">The trays of the bins.</param>
/// <param name="devices">The lifts.</param>
/// <param name="requests">The requests.</param>
/// <param name="service">The request service.</param>
/// <param name="currentUser">The caller.</param>
public sealed class VlmPickDispatcher(
    IRepository<PickingTaskLine> lines,
    VlmTrayDirectory trays,
    IRepository<VlmDevice> devices,
    IRepository<VlmRequest> requests,
    VlmRequestService service,
    ICurrentUserService currentUser)
{
    /// <summary>Sends the open stops of a task to the lifts.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests made now, in route order.</returns>
    public Task<IReadOnlyList<VlmRequest>> DispatchTaskAsync(PickingTask task, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        return DispatchCoreAsync(task, cancellationToken);
    }

    private async Task<IReadOnlyList<VlmRequest>> DispatchCoreAsync(PickingTask task, CancellationToken cancellationToken)
    {
        var taskId = task.Id;
        var stops = (await lines.ListAsync(l => l.PickingTaskId == taskId && (l.Status == WmsPickingItemStatuses.Pending || l.Status == WmsPickingItemStatuses.Skipped), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.RouteSequence)
            .ToList();
        if (stops.Count == 0)
        {
            return [];
        }

        var found = await trays.TraysAsync([.. stops.Select(l => l.SourceBinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var zoneIds = found.Values.Select(t => t.ZoneId).Distinct().ToList();
        var warehouseId = task.WarehouseId;
        var lifts = (await devices.ListAsync(d => d.WarehouseId == warehouseId && d.IsActive && d.WarehouseZoneId != null && zoneIds.Contains(d.WarehouseZoneId.Value), cancellationToken).ConfigureAwait(false))
            .OrderBy(d => d.Code, StringComparer.Ordinal)
            .GroupBy(d => d.WarehouseZoneId!.Value)
            .ToDictionary(g => g.Key, g => g.First());
        if (lifts.Count == 0)
        {
            return [];
        }

        var handled = await HandledAsync([.. stops.Select(l => l.Id)], cancellationToken).ConfigureAwait(false);
        var made = new List<VlmRequest>();
        foreach (var stop in stops)
        {
            if (!found.TryGetValue(stop.SourceBinId, out var tray) || !lifts.TryGetValue(tray.ZoneId, out var device) || handled.Contains(stop.Id))
            {
                continue;
            }

            var submission = new VlmSubmission(WmsVlmRequestTypes.Pick, tray.Code, Bay: null, PositionCode: null, stop.StockItemId, stop.LotId, stop.QuantityRequested, taskId, stop.Id);
            made.Add(await service.SubmitAsync(device, submission, currentUser.UserId, cancellationToken).ConfigureAwait(false));
        }

        return made;
    }

    private async Task<HashSet<Guid>> HandledAsync(IReadOnlyList<Guid> lineIds, CancellationToken cancellationToken)
    {
        string[] statuses = [.. WmsVlmRequestStatuses.Open, WmsVlmRequestStatuses.Completed];
        var rows = await requests.ListAsync(r => r.PickingTaskLineId != null && lineIds.Contains(r.PickingTaskLineId.Value) && statuses.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => r.PickingTaskLineId!.Value)];
    }
}
