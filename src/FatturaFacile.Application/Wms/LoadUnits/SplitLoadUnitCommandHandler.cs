// <copyright file="SplitLoadUnitCommandHandler.cs" company="Fattura Facile">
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
/// Splits content off a unit. The stock stays in its bin, only the unit content changes.
/// </summary>
/// <param name="scope">The unit scope.</param>
/// <param name="units">The load units.</param>
/// <param name="lines">The unit content.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="identifiers">The unit identifiers.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SplitLoadUnitCommandHandler(
    LoadUnitScope scope,
    IRepository<LoadUnit> units,
    IRepository<LoadUnitItem> lines,
    IRepository<StockQuant> quants,
    LoadUnitIdentifiers identifiers,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SplitLoadUnitCommand, LoadUnitDto>
{
    /// <inheritdoc />
    public Task<LoadUnitDto> Handle(SplitLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LoadUnitDto> HandleCoreAsync(SplitLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var source = await scope.LoadEditableAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var binId = source.BinId ?? throw LoadUnitActionErrors.WithoutBin();
        var created = await CreateAsync(source, binId, command.ContainerType.Value ?? WmsContainerTypes.EuroPallet, cancellationToken).ConfigureAwait(false);
        var sourceId = source.Id;
        var content = (await lines.ListAsync(l => l.LoadUnitId == sourceId, cancellationToken).ConfigureAwait(false)).ToList();
        var inBin = (await units.ListAsync(u => u.BinId == binId, cancellationToken).ConfigureAwait(false)).Select(u => u.Id).ToList();

        var wanted = command.Lines.Value!
            .GroupBy(l => (Item: l.StockItemId.Value!.Value, Lot: l.LotId.Value))
            .Select(g => (g.Key.Item, g.Key.Lot, Quantity: InventoryMath.Quantity(g.Sum(l => l.Quantity.Value!.Value))));
        foreach (var (itemId, lotId, quantity) in wanted)
        {
            var line = content.FirstOrDefault(l => l.StockItemId == itemId && l.LotId == lotId);
            if (line is null || line.Quantity < quantity)
            {
                throw LoadUnitActionErrors.UnpackExceeds();
            }

            // The bin must still hold what all its units claim, the moved quantity included.
            var onHand = (await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId, cancellationToken).ConfigureAwait(false)).Sum(q => q.QuantityOnHand);
            var packed = (await lines.ListAsync(l => inBin.Contains(l.LoadUnitId) && l.StockItemId == itemId && l.LotId == lotId, cancellationToken).ConfigureAwait(false)).Sum(l => l.Quantity);
            if (onHand < packed)
            {
                throw LoadUnitActionErrors.StockNotAvailable(Math.Max(0m, onHand - packed + quantity), quantity);
            }

            if (line.Quantity == quantity)
            {
                lines.Remove(line);
            }
            else
            {
                line.ChangeQuantity(line.Quantity - quantity);
                lines.Update(line);
            }

            var moved = new LoadUnitItem(created.Id, itemId, lotId, quantity);
            moved.AssignTenant(tenants.TenantId);
            await lines.AddAsync(moved, cancellationToken).ConfigureAwait(false);
        }

        units.Update(source);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(created, cancellationToken).ConfigureAwait(false);
    }

    private async Task<LoadUnit> CreateAsync(LoadUnit source, Guid binId, string type, CancellationToken cancellationToken)
    {
        var footprint = WmsContainerTypes.Footprint(type);
        var dimensions = new LoadUnitDimensions(WmsContainerTypes.TareKg(type), MaxWeightKg: null, footprint?.Length, footprint?.Width, HeightCm: null);
        var identity = new LoadUnitIdentity(
            await identifiers.NextLpnAsync(cancellationToken).ConfigureAwait(false),
            await identifiers.NextSsccAsync(cancellationToken).ConfigureAwait(false));
        var created = new LoadUnit(source.WarehouseId, binId, identity, type, dimensions);
        created.Describe(source.IsHazmat, notes: null);
        created.NestIn(source.ParentLoadUnitId);
        created.Open();
        created.AssignTenant(tenants.TenantId);
        await units.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
