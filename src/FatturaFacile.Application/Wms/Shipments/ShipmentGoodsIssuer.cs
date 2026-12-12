// <copyright file="ShipmentGoodsIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Books the goods of a dispatched shipment out of their bins.
/// </summary>
/// <param name="lines">The unit content.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="guard">The count and period guard.</param>
/// <param name="lotGuard">The lot guard.</param>
/// <param name="ledger">The stock ledger.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one goods issue.")]
public sealed class ShipmentGoodsIssuer(
    IRepository<LoadUnitItem> lines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    StockMovementGuard guard,
    WmsLotGuard lotGuard,
    StockLedgerPoster ledger,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    /// <summary>The type of the ledger movements.</summary>
    public const string MovementType = "shipment";

    /// <summary>The type of the originating document.</summary>
    public const string OriginType = "wms_shipment";

    /// <summary>Issues the content of the loads, one movement per bin, item and lot.</summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="loads">The bin and the unit ids of each load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task IssueAsync(WmsShipment shipment, IReadOnlyList<(Guid BinId, IReadOnlyList<Guid> Family)> loads, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(loads);
        return IssueCoreAsync(shipment, loads, cancellationToken);
    }

    private async Task IssueCoreAsync(WmsShipment shipment, IReadOnlyList<(Guid BinId, IReadOnlyList<Guid> Family)> loads, CancellationToken cancellationToken)
    {
        var content = new List<(Guid BinId, LoadUnitItem Line)>();
        foreach (var (binId, family) in loads)
        {
            var rows = await lines.ListAsync(l => family.Contains(l.LoadUnitId), cancellationToken).ConfigureAwait(false);
            content.AddRange(rows.Select(l => (binId, l)));
        }

        foreach (var group in content.GroupBy(c => (c.BinId, c.Line.StockItemId, c.Line.LotId)).OrderBy(g => g.Key.LotId is null).ThenBy(g => g.Key.StockItemId))
        {
            var bin = await bins.GetByIdAsync(group.Key.BinId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.LoadUnitBinOtherWarehouse(group.Key.BinId.ToString());
            await guard.EnsureAsync([bin], cancellationToken).ConfigureAwait(false);
            await lotGuard.EnsureIssuableAsync(group.Key.LotId, cancellationToken).ConfigureAwait(false);
            var item = await items.GetByIdAsync(group.Key.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.StockItemNotFound();
            var posting = new StockPosting(
                item,
                bin.Id,
                bin.Barcode,
                shipment.WarehouseId,
                -InventoryMath.Quantity(group.Sum(c => c.Line.Quantity)),
                0m,
                group.Key.LotId,
                OriginType,
                shipment.Id,
                string.Format(CultureInfo.InvariantCulture, "Shipment {0}", shipment.ShipmentNumber),
                MovementType);
            _ = await ledger.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);

            // The next posting reads the stock records again, so each one is written first.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
