// <copyright file="AddWarehouseLocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="AddWarehouseLocationCommand"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The location builder.</param>
public sealed class AddWarehouseLocationCommandHandler(IRepository<Warehouse> warehouses, WarehouseLocationBuilder builder)
    : IRequestHandler<AddWarehouseLocationCommand, WarehouseLocationDto>
{
    /// <inheritdoc/>
    public Task<WarehouseLocationDto> Handle(AddWarehouseLocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarehouseLocationDto> HandleCoreAsync(AddWarehouseLocationCommand command, CancellationToken cancellationToken)
    {
        var warehouse = await warehouses.GetByIdAsync(command.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), command.WarehouseId);
        var shelf = string.IsNullOrEmpty(command.ShelfCode.Value) ? null : command.ShelfCode.Value;
        var binCode = command.BinCode.Value!;
        var spec = new WarehouseLocationSpec(
            command.ZoneCode.Value!,
            command.ZoneName.Value,
            command.ZoneType.Value ?? WarehouseZone.StorageType,
            command.AisleCode.Value!,
            command.RackCode.Value!,
            shelf is null ? binCode : shelf + "-" + binCode,
            command.Barcode.Value!)
        {
            BinType = command.BinType.Value,
            PickSequence = command.PickSequence.Value,
            MaxWeightKg = command.MaxWeightKg.Value,
            MaxVolumeCbm = command.MaxVolumeCbm.Value,
            MaxQuantity = command.MaxQuantity.Value,
            CoordX = command.CoordX.Value,
            CoordY = command.CoordY.Value,
            CoordZ = command.CoordZ.Value,
            LengthCm = command.LengthCm.Value,
            WidthCm = command.WidthCm.Value,
            HeightCm = command.HeightCm.Value,
            AllowMixedSkus = command.AllowMixedSkus.Value ?? true,
            AllowMixedLots = command.AllowMixedLots.Value ?? true,
        };
        var bin = await builder.AddBinAsync(warehouse, spec, cancellationToken).ConfigureAwait(false);
        return new WarehouseLocationDto(bin.Id, warehouse.Id, bin.Code, bin.Barcode, bin.PickSequence, bin.BinType, bin.MaxQuantity);
    }
}
