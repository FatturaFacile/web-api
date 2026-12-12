// <copyright file="AddShipmentTrackingEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Handles <see cref="AddShipmentTrackingEventCommand"/> (the legacy "ShippingController::addTrackingEvent").
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="tracker">The tracking history.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class AddShipmentTrackingEventCommandHandler(IRepository<Shipment> shipments, ShipmentTracker tracker, ShipmentDtoBuilder builder, IUnitOfWork unitOfWork, IDateTimeProvider clock)
    : IRequestHandler<AddShipmentTrackingEventCommand, ShipmentDto>
{
    /// <inheritdoc/>
    public Task<ShipmentDto> Handle(AddShipmentTrackingEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(AddShipmentTrackingEventCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Shipment), command.Id);
        var occurredAt = command.OccurredAt.Value ?? clock.UtcNow;
        await tracker.RecordAsync(shipment, command.Status.Value!, occurredAt, command.Description.Value, command.Location.Value, ShipmentTrackingEvent.ManualSource, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await builder.BuildAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
