// <copyright file="PackLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="PackLoadUnitCommand"/> (Laravel "LoadUnitService::pack"): only stock that lies in the bin of the unit and is
/// not packed in another unit of that bin can be packed, and the loaded unit must not exceed its maximum weight.
/// </summary>
/// <param name="scope">The unit steps.</param>
/// <param name="units">The load units.</param>
/// <param name="lines">The content lines.</param>
/// <param name="quants">The stock records.</param>
/// <param name="metrics">The weight roll-up.</param>
/// <param name="tenants">The active company.</param>
public sealed class PackLoadUnitCommandHandler(
    LoadUnitScope scope,
    IRepository<LoadUnit> units,
    IRepository<LoadUnitItem> lines,
    IRepository<StockQuant> quants,
    LoadUnitMetricsBuilder metrics,
    ITenantProvider tenants)
    : IRequestHandler<PackLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(PackLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(PackLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadEditableAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var binId = unit.BinId ?? throw LoadUnitActionErrors.WithoutBin();
        var itemId = command.StockItemId.Value!.Value;
        var lotId = command.LotId.Value;
        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);

        var onHand = (await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId, cancellationToken).ConfigureAwait(false)).Sum(q => q.QuantityOnHand);
        var inBin = (await units.ListAsync(u => u.BinId == binId, cancellationToken).ConfigureAwait(false)).Select(u => u.Id).ToList();
        var packed = await lines.ListAsync(l => inBin.Contains(l.LoadUnitId) && l.StockItemId == itemId && l.LotId == lotId, cancellationToken).ConfigureAwait(false);
        var free = Math.Max(0m, onHand - packed.Sum(l => l.Quantity));
        if (free < quantity)
        {
            throw LoadUnitActionErrors.StockNotAvailable(free, quantity);
        }

        var line = packed.FirstOrDefault(l => l.LoadUnitId == unit.Id);
        if (line is null)
        {
            line = new LoadUnitItem(unit.Id, itemId, lotId, quantity);
            line.AssignTenant(tenants.TenantId);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            line.ChangeQuantity(line.Quantity + quantity);
            lines.Update(line);
        }

        unit.Open();
        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        if (unit.MaxWeightKg is { } max)
        {
            var gross = (await metrics.BuildAsync([unit], cancellationToken).ConfigureAwait(false))[unit.Id].GrossWeightKg;
            if (gross > max)
            {
                // The transaction of the command rolls the pack back.
                throw LoadUnitActionErrors.Overweight(max);
            }
        }

        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }
}
