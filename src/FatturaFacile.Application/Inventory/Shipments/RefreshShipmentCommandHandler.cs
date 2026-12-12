// <copyright file="RefreshShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Handles <see cref="RefreshShipmentCommand"/> (the legacy "ShippingManager::refresh").
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="carriers">The carriers.</param>
/// <param name="preparer">The check of the connection settings.</param>
/// <param name="gateway">The carrier APIs.</param>
/// <param name="tracker">The tracking history.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshShipmentCommandHandler(
    IRepository<Shipment> shipments,
    IRepository<ShippingCarrier> carriers,
    CarrierCallPreparer preparer,
    ICarrierGateway gateway,
    ShipmentTracker tracker,
    ShipmentDtoBuilder builder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshShipmentCommand, ShipmentDto>
{
    /// <inheritdoc/>
    public Task<ShipmentDto> Handle(RefreshShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(RefreshShipmentCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Shipment), command.Id);
        var carrier = await carriers.GetByIdAsync(shipment.ShippingCarrierId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(ShippingCarrier), shipment.ShippingCarrierId);
        if (!string.Equals(shipment.Status, Shipment.Cancelled, StringComparison.Ordinal) && !string.Equals(carrier.Driver, CarrierDrivers.Local, StringComparison.Ordinal))
        {
            var prepared = preparer.Prepare(carrier);
            var news = await gateway.TrackAsync(carrier, prepared.Credentials, shipment, cancellationToken).ConfigureAwait(false);
            foreach (var entry in news)
            {
                await tracker.RecordAsync(shipment, entry.Status, entry.OccurredAt, entry.Description, entry.Location, ShipmentTrackingEvent.CarrierSource, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await builder.BuildAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
