// <copyright file="ShipmentDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Builds the <see cref="ShipmentDto"/> of a shipment with its carrier tracking page and its tracking history (the legacy
/// "ShipmentResource").
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="events">The tracking events.</param>
public sealed class ShipmentDtoBuilder(IRepository<ShippingCarrier> carriers, IRepository<ShipmentTrackingEvent> events)
{
    /// <summary>
    /// The placeholder of the tracking number in the tracking URL template of a carrier.
    /// </summary>
    public const string TrackingPlaceholder = "{tracking_number}";

    /// <summary>
    /// Builds the DTO.
    /// </summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<ShipmentDto> BuildAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        return BuildCoreAsync(shipment, cancellationToken);
    }

    private async Task<ShipmentDto> BuildCoreAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        var shipmentId = shipment.Id;
        var carrier = await carriers.GetByIdAsync(shipment.ShippingCarrierId, cancellationToken).ConfigureAwait(false);
        var history = await events.ListAsync(e => e.ShipmentId == shipmentId, cancellationToken).ConfigureAwait(false);
        var template = carrier?.TrackingUrlTemplate;
        var url = template is not null && shipment.TrackingNumber is { } number
            ? template.Replace(TrackingPlaceholder, Uri.EscapeDataString(number), StringComparison.Ordinal)
            : template?.Replace(TrackingPlaceholder, string.Empty, StringComparison.Ordinal);
        return new ShipmentDto(
            shipment.Id,
            shipment.ShipmentNumber,
            shipment.ShippingCarrierId,
            shipment.StockPackingListId,
            shipment.DeliveryNoteId,
            shipment.Status,
            shipment.TrackingNumber,
            url,
            ShipmentRecipients.Read(shipment.RecipientJson),
            shipment.PackagesCount,
            shipment.GrossWeightKg,
            shipment.LabelFormat,
            shipment.DeliveredAt,
            [.. history.OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).Select(e => new ShipmentTrackingEventDto(e.Status, e.Description, e.Location, e.OccurredAt, e.Source))]);
    }
}
