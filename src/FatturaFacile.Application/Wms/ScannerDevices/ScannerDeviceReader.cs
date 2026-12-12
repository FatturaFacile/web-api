// <copyright file="ScannerDeviceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Presents scanning devices with their profile and warehouse.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="clock">The clock.</param>
public sealed class ScannerDeviceReader(IRepository<ScannerProfile> profiles, IRepository<Warehouse> warehouses, IDateTimeProvider clock)
{
    /// <summary>
    /// Presents the devices.
    /// </summary>
    /// <param name="devices">The devices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per device, in the order given.</returns>
    public Task<IReadOnlyList<ScannerDeviceDto>> PresentAsync(IReadOnlyList<ScannerDevice> devices, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(devices);
        return PresentCoreAsync(devices, cancellationToken);
    }

    private static ScannerDeviceDto ToDto(ScannerDevice d, bool online, WmsRefDto? profile, WmsRefDto? warehouse) =>
        new(
            d.Id,
            d.DeviceUid,
            d.Name,
            d.VendorDriver,
            d.Model,
            d.OsVersion,
            d.AppVersion,
            d.Status,
            d.WarehouseId,
            d.WarehouseZoneId,
            d.ProfileId,
            d.AssignedUserId,
            d.BatteryLevel,
            d.IsCharging,
            d.Connectivity,
            online,
            d.LastIp,
            d.RegisteredAt,
            d.LastHeartbeatAt,
            WmsJsonText.ToObject(d.TelemetryJson),
            profile,
            warehouse);

    private async Task<IReadOnlyList<ScannerDeviceDto>> PresentCoreAsync(IReadOnlyList<ScannerDevice> devices, CancellationToken cancellationToken)
    {
        var profileIds = devices.Where(d => d.ProfileId is not null).Select(d => d.ProfileId!.Value).Distinct().ToList();
        var warehouseIds = devices.Where(d => d.WarehouseId is not null).Select(d => d.WarehouseId!.Value).Distinct().ToList();
        var profileRows = profileIds.Count == 0 ? [] : await profiles.ListAsync(p => profileIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var warehouseRows = warehouseIds.Count == 0 ? [] : await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var profileById = profileRows.ToDictionary(p => p.Id, p => new WmsRefDto(p.Id, p.Code, p.Name));
        var warehouseById = warehouseRows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        var now = clock.UtcNow;
        return
        [
            .. devices.Select(d => ToDto(
                d,
                d.IsOnline(now, WmsScanningDefaults.HeartbeatStaleMinutes),
                d.ProfileId is { } profile ? profileById.GetValueOrDefault(profile) : null,
                d.WarehouseId is { } warehouse ? warehouseById.GetValueOrDefault(warehouse) : null)),
        ];
    }
}
