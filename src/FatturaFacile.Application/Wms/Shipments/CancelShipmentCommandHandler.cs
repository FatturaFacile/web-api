// <copyright file="CancelShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Handles <see cref="CancelShipmentCommand"/>; the load units of a cancelled shipment can be shipped again.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelShipmentCommandHandler(IRepository<WmsShipment> shipments, ShipmentReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelShipmentCommand, ShipmentDto>
{
    /// <inheritdoc />
    public Task<ShipmentDto> Handle(CancelShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(CancelShipmentCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.ShipmentId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.NotFound();
        if (shipment.ManifestId is not null
            || string.Equals(shipment.Status, WmsShipmentStatuses.Dispatched, StringComparison.Ordinal)
            || string.Equals(shipment.Status, WmsShipmentStatuses.Cancelled, StringComparison.Ordinal))
        {
            throw ShipmentErrors.Status(shipment.Status);
        }

        shipment.Cancel();
        shipments.Update(shipment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
