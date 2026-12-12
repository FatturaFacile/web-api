// <copyright file="CreateShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Creates a draft shipment with its weights, price and waybill.
/// </summary>
/// <param name="services">The carrier services.</param>
/// <param name="units">The load units.</param>
/// <param name="shipments">The shipments.</param>
/// <param name="packages">The shipment load units.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="waybills">The waybill builder.</param>
/// <param name="metrics">The unit metrics.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="reader">The reader.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateShipmentCommandHandler(
    IRepository<CarrierService> services,
    IRepository<LoadUnit> units,
    IRepository<WmsShipment> shipments,
    IRepository<WmsShipmentLoadUnit> packages,
    IRepository<Warehouse> warehouses,
    ShipmentWaybillBuilder waybills,
    LoadUnitMetricsBuilder metrics,
    ShipmentNumbering numbering,
    ShipmentReader reader,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateShipmentCommand, ShipmentDto>
{
    /// <inheritdoc />
    public Task<ShipmentDto> Handle(CreateShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(CreateShipmentCommand command, CancellationToken cancellationToken)
    {
        var service = await services.GetByIdAsync(command.CarrierServiceId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.ServiceInactive();
        if (!service.IsActive)
        {
            throw ShipmentErrors.ServiceInactive();
        }

        var warehouseId = command.WarehouseId.Value!.Value;
        var rows = await LoadUnitsAsync(command, warehouseId, cancellationToken).ConfigureAwait(false);
        var measured = await metrics.BuildAsync(rows, cancellationToken).ConfigureAwait(false);
        var loads = rows.Select(u => (Unit: u, Weight: measured[u.Id].GrossWeightKg, Volumetric: ShipmentRating.VolumetricWeight(measured[u.Id].VolumeM3, service.VolumetricDivisor))).ToList();
        var gross = loads.Sum(l => l.Weight);
        var volumetric = loads.Sum(l => l.Volumetric);
        var chargeable = Math.Max(gross, volumetric);
        if (service.MaxWeightKg is { } max && chargeable > max)
        {
            throw ShipmentErrors.ServiceMaxWeight(max);
        }

        var destination = new ShipmentDestination(
            command.RecipientName.Value!,
            command.RecipientAddress.Value!,
            command.RecipientPostalCode.Value!,
            command.RecipientCity.Value!,
            command.RecipientPhone.Value,
            command.DestinationCountry.Value!,
            command.RateZone.Value);
        var number = await numbering.NextNumberAsync(cancellationToken).ConfigureAwait(false);
        var shipment = new WmsShipment(warehouseId, service.Id, number, destination);
        var pallets = rows.Count(u => u.ContainerType.Contains("pallet", StringComparison.Ordinal));
        shipment.Plan(command.DockDoorId.Value, command.PlannedAt.Value);
        shipment.Rate(new ShipmentFigures(rows.Count - pallets, pallets, gross, volumetric, chargeable, ShipmentRating.Price(service.RateCard, shipment.RateZone, chargeable)));
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.UnitUnknown();
        var waybill = await waybills.BuildAsync(shipment, warehouse, loads.ConvertAll(l => (l.Unit, l.Weight)), cancellationToken).ConfigureAwait(false);
        shipment.RecordWaybill(JsonSerializer.Serialize(waybill));
        shipment.AssignTenant(tenants.TenantId);
        await shipments.AddAsync(shipment, cancellationToken).ConfigureAwait(false);
        foreach (var (unit, weight, volume) in loads)
        {
            var package = new WmsShipmentLoadUnit(shipment.Id, unit.Id, weight, volume);
            package.AssignTenant(tenants.TenantId);
            await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);

            // The version bump refuses a concurrent shipment of the same unit.
            units.Update(unit);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentOneAsync(shipment, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<LoadUnit>> LoadUnitsAsync(CreateShipmentCommand command, Guid warehouseId, CancellationToken cancellationToken)
    {
        var ids = command.LoadUnitIds.Value!.Select(Guid.Parse).Distinct().ToList();
        var rows = await units.ListAsync(u => ids.Contains(u.Id), cancellationToken).ConfigureAwait(false);
        if (rows.Count != ids.Count)
        {
            throw ShipmentErrors.UnitUnknown();
        }

        var taken = (await packages.ListAsync(p => ids.Contains(p.LoadUnitId), cancellationToken).ConfigureAwait(false)).Select(p => p.ShipmentId).Distinct().ToList();
        if (taken.Count > 0 && await shipments.AnyAsync(s => taken.Contains(s.Id) && s.Status != WmsShipmentStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
        {
            throw ShipmentErrors.UnitAlreadyShipped();
        }

        var unready = rows.FirstOrDefault(u => u.WarehouseId != warehouseId || u.ParentLoadUnitId is not null || !string.Equals(u.Status, WmsLoadUnitStatuses.Staged, StringComparison.Ordinal));
        return unready is null ? [.. rows.OrderBy(u => ids.IndexOf(u.Id))] : throw ShipmentErrors.UnitNotStaged(unready.Lpn);
    }
}
