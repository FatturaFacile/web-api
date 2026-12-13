// <copyright file="DispatchManifestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Handles <see cref="DispatchManifestCommand"/>.
/// </summary>
/// <param name="manifests">The manifests.</param>
/// <param name="shipments">The shipments.</param>
/// <param name="dispatcher">The dispatch of one shipment.</param>
/// <param name="reader">The reader.</param>
public sealed class DispatchManifestCommandHandler(
    IRepository<WmsCarrierManifest> manifests,
    IRepository<WmsShipment> shipments,
    ShipmentDispatcher dispatcher,
    ManifestReader reader)
    : IRequestHandler<DispatchManifestCommand, ManifestDto>
{
    /// <inheritdoc />
    public Task<ManifestDto> Handle(DispatchManifestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManifestDto> HandleCoreAsync(DispatchManifestCommand command, CancellationToken cancellationToken)
    {
        var manifest = await manifests.GetByIdAsync(command.ManifestId, cancellationToken).ConfigureAwait(false) ?? throw ManifestErrors.NotFound();
        var rows = await reader.ShipmentsOfAsync(manifest.Id, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows.Where(s => string.Equals(s.Status, WmsShipmentStatuses.Manifested, StringComparison.Ordinal)))
        {
            var shipment = await shipments.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? row;
            await dispatcher.DispatchAsync(shipment, cancellationToken).ConfigureAwait(false);
        }

        return await reader.PresentDetailAsync(manifest, cancellationToken).ConfigureAwait(false);
    }
}
