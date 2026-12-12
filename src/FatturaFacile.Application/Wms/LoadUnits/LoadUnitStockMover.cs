// <copyright file="LoadUnitStockMover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Posts the stock movements of a unit move: one double-entry movement per item and lot packed in the units, so the ledger stays
/// the only writer of quantities.
/// </summary>
/// <param name="lines">The content lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="executor">The stock transfer.</param>
/// <param name="lotGuard">The lot restrictions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LoadUnitStockMover(
    IRepository<LoadUnitItem> lines,
    IRepository<StockItem> items,
    StockTransferExecutor executor,
    WmsLotGuard lotGuard,
    IUnitOfWork unitOfWork)
{
    /// <summary>The movement type of a unit move.</summary>
    public const string MovementType = "load_unit_move";

    /// <summary>The reference type of the movements.</summary>
    public const string ReferenceType = "wms_load_unit";

    /// <summary>Moves the content of the units from the source to the destination bin.</summary>
    /// <param name="unit">The moved unit.</param>
    /// <param name="family">The unit and the units nested in it.</param>
    /// <param name="source">The source bin.</param>
    /// <param name="destination">The destination bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task MoveAsync(LoadUnit unit, IReadOnlyList<Guid> family, WarehouseBin source, WarehouseBin destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(family);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        return MoveCoreAsync(unit, family, source, destination, cancellationToken);
    }

    private async Task MoveCoreAsync(LoadUnit unit, IReadOnlyList<Guid> family, WarehouseBin source, WarehouseBin destination, CancellationToken cancellationToken)
    {
        var content = await lines.ListAsync(l => family.Contains(l.LoadUnitId), cancellationToken).ConfigureAwait(false);
        foreach (var group in content.GroupBy(l => (l.StockItemId, l.LotId)).OrderBy(g => g.Key.LotId is null).ThenBy(g => g.Key.StockItemId))
        {
            await lotGuard.EnsureMovableAsync(group.Key.LotId, destination, cancellationToken).ConfigureAwait(false);
            var item = await items.GetByIdAsync(group.Key.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.StockItemNotFound();
            var transfer = new StockTransfer(
                item,
                source,
                destination,
                unit.WarehouseId,
                group.Sum(l => l.Quantity),
                group.Key.LotId,
                UnitCost: 0m,
                MovementType,
                ReferenceType,
                unit.Id,
                "WMS load unit move");
            var movement = await executor.ExecuteAsync(transfer, cancellationToken).ConfigureAwait(false);
            await lotGuard.EnsureMovableAsync(movement.LotId, destination, cancellationToken).ConfigureAwait(false);

            // The next transfer reads the stock records again, so each one is written first.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
