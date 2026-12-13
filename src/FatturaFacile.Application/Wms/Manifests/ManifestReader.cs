// <copyright file="ManifestReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Builds the DTOs of manifests.
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="shipments">The shipments.</param>
/// <param name="reader">The shipment reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ManifestReader(IRepository<ShippingCarrier> carriers, IRepository<WmsShipment> shipments, ShipmentReader reader, IMapper mapper)
{
    /// <summary>Presents manifests with their carrier.</summary>
    /// <param name="manifests">The manifests.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs in the same order.</returns>
    public Task<IReadOnlyList<ManifestDto>> PresentAsync(IReadOnlyList<WmsCarrierManifest> manifests, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(manifests);
        return PresentCoreAsync(manifests, cancellationToken);
    }

    /// <summary>Presents one manifest with its carrier and shipments.</summary>
    /// <param name="manifest">The manifest.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<ManifestDto> PresentDetailAsync(WmsCarrierManifest manifest, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        return PresentDetailCoreAsync(manifest, cancellationToken);
    }

    /// <summary>Reads the shipments of a manifest, by number.</summary>
    /// <param name="manifestId">The manifest.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipments.</returns>
    public async Task<IReadOnlyList<WmsShipment>> ShipmentsOfAsync(Guid manifestId, CancellationToken cancellationToken)
    {
        var rows = await shipments.ListAsync(s => s.ManifestId == manifestId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.ShipmentNumber, StringComparer.Ordinal)];
    }

    private async Task<ManifestDto> PresentDetailCoreAsync(WmsCarrierManifest manifest, CancellationToken cancellationToken)
    {
        var presented = (await PresentAsync([manifest], cancellationToken).ConfigureAwait(false))[0];
        var rows = await ShipmentsOfAsync(manifest.Id, cancellationToken).ConfigureAwait(false);
        return presented with { Shipments = await reader.PresentAsync(rows, cancellationToken).ConfigureAwait(false) };
    }

    private ManifestDto Present(WmsCarrierManifest manifest, ShippingCarrier? carrier) =>
        mapper.Map<ManifestDto>(manifest) with { Carrier = carrier is null ? null : new WmsRefDto(carrier.Id, carrier.Code, carrier.Name) };

    private async Task<IReadOnlyList<ManifestDto>> PresentCoreAsync(IReadOnlyList<WmsCarrierManifest> manifests, CancellationToken cancellationToken)
    {
        var ids = manifests.Select(m => m.ShippingCarrierId).Distinct().ToList();
        var byId = (await carriers.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return manifests.Select(m => Present(m, byId.GetValueOrDefault(m.ShippingCarrierId))).ToList();
    }
}
