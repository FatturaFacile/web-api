// <copyright file="VlmDeviceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Presents vertical lift modules with their warehouse and zone.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="zones">The warehouse zones.</param>
public sealed class VlmDeviceReader(IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones)
{
    /// <summary>Presents the lifts.</summary>
    /// <param name="devices">The lifts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per lift, in the order given.</returns>
    public Task<IReadOnlyList<VlmDeviceDto>> PresentAsync(IReadOnlyList<VlmDevice> devices, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(devices);
        return PresentCoreAsync(devices, cancellationToken);
    }

    private async Task<IReadOnlyList<VlmDeviceDto>> PresentCoreAsync(IReadOnlyList<VlmDevice> devices, CancellationToken cancellationToken)
    {
        var warehouseIds = devices.Select(d => d.WarehouseId).Distinct().ToList();
        var zoneIds = devices.Where(d => d.WarehouseZoneId is not null).Select(d => d.WarehouseZoneId!.Value).Distinct().ToList();
        var warehouseRows = warehouseIds.Count == 0 ? [] : await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var zoneRows = zoneIds.Count == 0 ? [] : await zones.ListAsync(z => zoneIds.Contains(z.Id), cancellationToken).ConfigureAwait(false);
        var warehouseById = warehouseRows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        var zoneById = zoneRows.ToDictionary(z => z.Id, z => new WmsRefDto(z.Id, z.Code, z.Name));
        return
        [
            .. devices.Select(d => new VlmDeviceDto(
                d.Id,
                d.WarehouseId,
                d.WarehouseZoneId,
                d.Code,
                d.Name,
                d.Vendor,
                d.EndpointUrl,
                d.Status,
                d.IsActive,
                d.SettingsJson is null ? null : WmsJsonText.ToObject(d.SettingsJson),
                !string.IsNullOrEmpty(d.AuthTokenProtected),
                !string.IsNullOrEmpty(d.CallbackSecretProtected),
                VlmCallbackRoute.PathOf(d.Id),
                d.LastSeenAt,
                d.LastError,
                d.Notes,
                warehouseById.GetValueOrDefault(d.WarehouseId),
                d.WarehouseZoneId is { } zone ? zoneById.GetValueOrDefault(zone) : null,
                d.CreatedAt,
                d.UpdatedAt)),
        ];
    }
}
