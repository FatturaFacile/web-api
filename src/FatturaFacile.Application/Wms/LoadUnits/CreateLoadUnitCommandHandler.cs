// <copyright file="CreateLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="CreateLoadUnitCommand"/> (Laravel "LoadUnitService::create"): the unit starts empty and created, with the standard
/// tare and footprint of its container type unless the form gives them, and the bin must lie in the warehouse of the unit.
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="directory">The bin directory.</param>
/// <param name="identifiers">The identifier allocation.</param>
/// <param name="reader">The load unit presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateLoadUnitCommandHandler(
    IRepository<LoadUnit> units,
    WmsBinDirectory directory,
    LoadUnitIdentifiers identifiers,
    LoadUnitReader reader,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(CreateLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(CreateLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var type = command.ContainerType.Value!;
        if (command.BinId.Value is { } binId)
        {
            var bin = await directory.FindAsync(binId, cancellationToken).ConfigureAwait(false);
            if (bin is null || bin.WarehouseId != warehouseId)
            {
                throw WmsErrors.LoadUnitBinOtherWarehouse(bin?.Code ?? binId.ToString());
            }
        }

        var footprint = WmsContainerTypes.Footprint(type);
        var dimensions = new LoadUnitDimensions(
            command.TareWeightKg.Value ?? WmsContainerTypes.TareKg(type),
            command.MaxWeightKg.Value,
            command.LengthCm.Value ?? footprint?.Length,
            command.WidthCm.Value ?? footprint?.Width,
            command.HeightCm.Value);
        var lpn = string.IsNullOrEmpty(command.Lpn.Value) ? await identifiers.NextLpnAsync(cancellationToken).ConfigureAwait(false) : command.Lpn.Value;
        var sscc = await identifiers.NextSsccAsync(cancellationToken).ConfigureAwait(false);
        var unit = new LoadUnit(warehouseId, command.BinId.Value, new LoadUnitIdentity(lpn, sscc), type, dimensions);
        unit.Describe(command.IsHazmat.Value ?? false, command.Notes.Value);
        unit.AssignTenant(tenants.TenantId);
        await units.AddAsync(unit, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([unit], cancellationToken).ConfigureAwait(false))[0];
    }
}
