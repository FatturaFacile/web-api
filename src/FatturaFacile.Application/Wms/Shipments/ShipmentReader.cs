// <copyright file="ShipmentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Builds the DTOs of shipments.
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="carriers">The carriers.</param>
/// <param name="doors">The dock doors.</param>
/// <param name="packages">The shipment load units.</param>
/// <param name="units">The load units.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ShipmentReader(
    IRepository<CarrierService> services,
    IRepository<ShippingCarrier> carriers,
    IRepository<DockDoor> doors,
    IRepository<WmsShipmentLoadUnit> packages,
    IRepository<LoadUnit> units,
    IMapper mapper)
{
    /// <summary>Presents shipments.</summary>
    /// <param name="shipments">The shipments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs in the same order.</returns>
    public Task<IReadOnlyList<ShipmentDto>> PresentAsync(IReadOnlyList<WmsShipment> shipments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipments);
        return PresentCoreAsync(shipments, cancellationToken);
    }

    /// <summary>Presents one shipment.</summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<ShipmentDto> PresentOneAsync(WmsShipment shipment, CancellationToken cancellationToken) =>
        (await PresentAsync([shipment], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<ShipmentDto>> PresentCoreAsync(IReadOnlyList<WmsShipment> shipments, CancellationToken cancellationToken)
    {
        if (shipments.Count == 0)
        {
            return [];
        }

        var ids = shipments.Select(s => s.Id).ToList();
        var serviceIds = shipments.Select(s => s.CarrierServiceId).Distinct().ToList();
        var doorIds = shipments.Select(s => s.DockDoorId).OfType<Guid>().Distinct().ToList();
        var serviceRows = await services.ListAsync(s => serviceIds.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var carrierIds = serviceRows.Select(s => s.ShippingCarrierId).Distinct().ToList();
        var carrierRows = (await carriers.ListAsync(c => carrierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var doorRows = doorIds.Count == 0
            ? []
            : (await doors.ListAsync(d => doorIds.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id, mapper.Map<ShipmentDockDoorDto>);
        var packageRows = await packages.ListAsync(p => ids.Contains(p.ShipmentId), cancellationToken).ConfigureAwait(false);
        var unitIds = packageRows.Select(p => p.LoadUnitId).Distinct().ToList();
        var unitRows = (await units.ListAsync(u => unitIds.Contains(u.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(u => u.Id);
        var packagesOf = packageRows.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id).ToLookup(p => p.ShipmentId);
        var serviceById = serviceRows.ToDictionary(s => s.Id);

        return shipments.Select(shipment =>
        {
            var service = serviceById.GetValueOrDefault(shipment.CarrierServiceId);
            var carrier = service is null ? null : carrierRows.GetValueOrDefault(service.ShippingCarrierId);
            var template = service?.TrackingUrlTemplate ?? carrier?.TrackingUrlTemplate;
            var carrierRef = carrier is null ? null : new WmsRefDto(carrier.Id, carrier.Code, carrier.Name);
            return mapper.Map<ShipmentDto>(shipment) with
            {
                Recipient = new ShipmentRecipientDto(shipment.RecipientName, shipment.RecipientAddress, shipment.RecipientPostalCode, shipment.RecipientCity, shipment.RecipientPhone),
                TrackingUrl = template is not null && shipment.TrackingNumber is { } tracking ? template.Replace("{tracking_number}", tracking, StringComparison.Ordinal) : null,
                WaybillData = shipment.Waybill is { } waybill ? JsonSerializer.Deserialize<ShipmentWaybill>(waybill) : null,
                Service = service is null
                    ? null
                    : mapper.Map<ShipmentServiceDto>(service) with { Carrier = carrierRef },
                DockDoor = shipment.DockDoorId is { } door ? doorRows.GetValueOrDefault(door) : null,
                Packages = packagesOf[shipment.Id].Select(p => mapper.Map<ShipmentPackageDto>(p) with
                {
                    Lpn = unitRows.GetValueOrDefault(p.LoadUnitId)?.Lpn,
                    Sscc = unitRows.GetValueOrDefault(p.LoadUnitId)?.Sscc,
                }).ToList(),
            };
        }).ToList();
    }
}
