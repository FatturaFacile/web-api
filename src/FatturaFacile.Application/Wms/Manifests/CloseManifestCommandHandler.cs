// <copyright file="CloseManifestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Handles <see cref="CloseManifestCommand"/>.
/// </summary>
/// <param name="manifests">The manifests.</param>
/// <param name="shipments">The shipments.</param>
/// <param name="services">The carrier services.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseManifestCommandHandler(
    IRepository<WmsCarrierManifest> manifests,
    IRepository<WmsShipment> shipments,
    IRepository<CarrierService> services,
    ManifestReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CloseManifestCommand, ManifestDto>
{
    /// <inheritdoc />
    public Task<ManifestDto> Handle(CloseManifestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManifestDto> HandleCoreAsync(CloseManifestCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var carrierId = command.ShippingCarrierId.Value!.Value;
        var serviceIds = (await services.ListAsync(s => s.ShippingCarrierId == carrierId, cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToList();
        var rows = await shipments.ListAsync(
            s => s.WarehouseId == warehouseId && s.Status == WmsShipmentStatuses.Labelled && s.ManifestId == null && serviceIds.Contains(s.CarrierServiceId),
            cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            throw ManifestErrors.Empty();
        }

        var now = clock.UtcNow;
        var day = command.ManifestDate.Value ?? DateOnly.FromDateTime(now);
        var serial = await manifests.CountAsync(m => m.ManifestDate == day, cancellationToken).ConfigureAwait(false) + 1;
        var number = string.Create(CultureInfo.InvariantCulture, $"MAN-{day:yyyyMMdd}-{serial:D3}");
        var manifest = new WmsCarrierManifest(warehouseId, carrierId, number, day);
        manifest.Close(rows.Count, rows.Sum(s => s.ParcelsCount + s.PalletsCount), rows.Sum(s => s.GrossWeightKg), now, currentUser.UserId);
        await manifests.AddAsync(manifest, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            var shipment = await shipments.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? row;
            shipment.Manifest(manifest.Id);
            shipments.Update(shipment);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentDetailAsync(manifest, cancellationToken).ConfigureAwait(false);
    }
}
