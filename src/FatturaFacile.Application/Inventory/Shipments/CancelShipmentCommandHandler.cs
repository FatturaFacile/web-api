// <copyright file="CancelShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Handles <see cref="CancelShipmentCommand"/> (the legacy "ShippingManager::cancel").
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="carriers">The carriers.</param>
/// <param name="preparer">The check of the connection settings.</param>
/// <param name="gateway">The carrier APIs.</param>
/// <param name="tracker">The tracking history.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CancelShipmentCommandHandler(
    IRepository<Shipment> shipments,
    IRepository<ShippingCarrier> carriers,
    CarrierCallPreparer preparer,
    ICarrierGateway gateway,
    ShipmentTracker tracker,
    ShipmentDtoBuilder builder,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : IRequestHandler<CancelShipmentCommand, CancelShipmentResultDto>
{
    /// <inheritdoc/>
    public Task<CancelShipmentResultDto> Handle(CancelShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CancelShipmentResultDto> HandleCoreAsync(CancelShipmentCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Shipment), command.Id);
        if (shipment.IsFinal || string.Equals(shipment.Status, Shipment.Returned, StringComparison.Ordinal))
        {
            throw InventoryShipmentErrors.ShipmentNotCancellable(shipment.Status);
        }

        var carrier = await carriers.GetByIdAsync(shipment.ShippingCarrierId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(ShippingCarrier), shipment.ShippingCarrierId);
        var definition = CarrierDrivers.Find(carrier.Driver) ?? throw InventoryErrors.DriverUnavailable(carrier.Driver);
        var notified = definition.Capabilities.Cancel;
        if (notified)
        {
            var prepared = preparer.Prepare(carrier);
            await gateway.CancelAsync(carrier, prepared.Credentials, shipment, cancellationToken).ConfigureAwait(false);
        }
        else if (!string.Equals(shipment.Status, Shipment.Booked, StringComparison.Ordinal))
        {
            throw InventoryShipmentErrors.CarrierCannotCancel(carrier.Code);
        }

        var note = notified ? "Cancelled with the carrier" : "Cancelled in the application, the carrier was not notified";
        var source = notified ? ShipmentTrackingEvent.CarrierSource : ShipmentTrackingEvent.SystemSource;
        await tracker.RecordAsync(shipment, Shipment.Cancelled, clock.UtcNow, note, location: null, source, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CancelShipmentResultDto(notified, await builder.BuildAsync(shipment, cancellationToken).ConfigureAwait(false));
    }
}
