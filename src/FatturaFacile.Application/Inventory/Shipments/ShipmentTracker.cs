// <copyright file="ShipmentTracker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Keeps the tracking history of the shipments (the legacy "ShippingManager::record"): an event already stored for the same status and
/// moment is not stored twice, and a shipment that is delivered or cancelled keeps its status when late news arrive.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="events">The tracking events.</param>
public sealed class ShipmentTracker(IRepository<Shipment> shipments, IRepository<ShipmentTrackingEvent> events)
{
    /// <summary>
    /// Records a status of a shipment.
    /// </summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="status">The status.</param>
    /// <param name="occurredAt">When the status happened (UTC).</param>
    /// <param name="description">The description, if any.</param>
    /// <param name="location">The location, if any.</param>
    /// <param name="source">Where the status comes from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is recorded.</returns>
    public Task RecordAsync(Shipment shipment, string status, DateTime occurredAt, string? description, string? location, string source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        return RecordCoreAsync(shipment, status, occurredAt, description, location, source, cancellationToken);
    }

    private async Task RecordCoreAsync(Shipment shipment, string status, DateTime occurredAt, string? description, string? location, string source, CancellationToken cancellationToken)
    {
        var shipmentId = shipment.Id;
        var known = await events.AnyAsync(e => e.ShipmentId == shipmentId && e.Status == status && e.OccurredAt == occurredAt, cancellationToken).ConfigureAwait(false);
        if (!known)
        {
            var entry = new ShipmentTrackingEvent(shipmentId, status, occurredAt, source);
            entry.Describe(description, location);
            entry.AssignTenant(shipment.TenantId);
            await events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        if (shipment.MoveTo(status, occurredAt))
        {
            shipments.Update(shipment);
        }
    }
}
