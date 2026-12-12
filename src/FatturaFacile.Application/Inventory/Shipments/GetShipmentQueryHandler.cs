// <copyright file="GetShipmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Shipments;

/// <summary>
/// Handles <see cref="GetShipmentQuery"/> (the legacy "ShippingController::showShipment").
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class GetShipmentQueryHandler(IRepository<Shipment> shipments, ShipmentDtoBuilder builder) : IRequestHandler<GetShipmentQuery, ShipmentDto>
{
    /// <inheritdoc/>
    public Task<ShipmentDto> Handle(GetShipmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(GetShipmentQuery request, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Shipment), request.Id);
        return await builder.BuildAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
