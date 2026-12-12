// <copyright file="BookShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Handles <see cref="BookShipmentCommand"/> (the legacy "ShippingManager::book"): the shipment is numbered "SHP-yyyyMMdd-XXXXXX", booked
/// with the driver of the carrier (a local carrier makes its own tracking number and label) and its first tracking event is "booked".
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="shipments">The shipments.</param>
/// <param name="preparer">The check of the connection settings.</param>
/// <param name="gateway">The carrier APIs.</param>
/// <param name="tracker">The tracking history.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class BookShipmentCommandHandler(
    IRepository<ShippingCarrier> carriers,
    IRepository<Shipment> shipments,
    CarrierCallPreparer preparer,
    ICarrierGateway gateway,
    ShipmentTracker tracker,
    ShipmentDtoBuilder builder,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : IRequestHandler<BookShipmentCommand, ShipmentDto>
{
    /// <inheritdoc/>
    public Task<ShipmentDto> Handle(BookShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(BookShipmentCommand command, CancellationToken cancellationToken)
    {
        var carrierId = command.ShippingCarrierId.Value!.Value;
        var carrier = await carriers.GetByIdAsync(carrierId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(ShippingCarrier), carrierId);
        if (!carrier.IsActive)
        {
            throw InventoryErrors.InactiveCarrier(carrier.Code);
        }

        var recipient = command.Recipient.Value!;
        var now = clock.UtcNow;
        var number = string.Create(CultureInfo.InvariantCulture, $"SHP-{now:yyyyMMdd}-{LocalCarrierBooking.RandomText(6)}");
        var parcel = new CarrierBookingRequest(number, command.PackagesCount.Value ?? 1, command.GrossWeightKg.Value, recipient, command.LabelFormat.Value, command.ServiceCode.Value);
        var booking = await BookAsync(carrier, parcel, cancellationToken).ConfigureAwait(false);

        var shipment = new Shipment(carrier.Id, number, ShipmentRecipients.Write(recipient));
        shipment.Pack(command.StockPackingListId.Value, command.DeliveryNoteId.Value, parcel.PackagesCount, parcel.GrossWeightKg);
        shipment.Book(booking.TrackingNumber, booking.CarrierReference, booking.LabelFormat, booking.LabelContent);
        await shipments.AddAsync(shipment, cancellationToken).ConfigureAwait(false);
        await tracker.RecordAsync(shipment, Shipment.Booked, now, description: null, location: null, ShipmentTrackingEvent.SystemSource, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await builder.BuildAsync(shipment, cancellationToken).ConfigureAwait(false);
    }

    private Task<CarrierBooking> BookAsync(ShippingCarrier carrier, CarrierBookingRequest parcel, CancellationToken cancellationToken)
    {
        if (string.Equals(carrier.Driver, CarrierDrivers.Local, StringComparison.Ordinal))
        {
            return Task.FromResult(LocalCarrierBooking.Book(carrier, parcel));
        }

        var prepared = preparer.Prepare(carrier);
        return gateway.BookAsync(carrier, prepared.Credentials, parcel, cancellationToken);
    }
}
