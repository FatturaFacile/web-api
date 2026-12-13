// <copyright file="DispatchShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Books the content of the shipment out of the staging bins and marks the units shipped.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="dispatcher">The dispatch of one shipment.</param>
/// <param name="reader">The reader.</param>
public sealed class DispatchShipmentCommandHandler(IRepository<WmsShipment> shipments, ShipmentDispatcher dispatcher, ShipmentReader reader)
    : IRequestHandler<DispatchShipmentCommand, ShipmentDto>
{
    /// <inheritdoc />
    public Task<ShipmentDto> Handle(DispatchShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(DispatchShipmentCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.ShipmentId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.NotFound();
        await dispatcher.DispatchAsync(shipment, cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
