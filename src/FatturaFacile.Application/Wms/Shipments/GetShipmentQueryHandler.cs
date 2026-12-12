// <copyright file="GetShipmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Reads one shipment.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="reader">The reader.</param>
public sealed class GetShipmentQueryHandler(IRepository<WmsShipment> shipments, ShipmentReader reader)
    : IRequestHandler<GetShipmentQuery, ShipmentDto>
{
    /// <inheritdoc />
    public Task<ShipmentDto> Handle(GetShipmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(GetShipmentQuery query, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(query.ShipmentId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.NotFound();
        return await reader.PresentOneAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
