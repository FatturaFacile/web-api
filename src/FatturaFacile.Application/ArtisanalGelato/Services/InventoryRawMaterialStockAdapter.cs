// <copyright file="InventoryRawMaterialStockAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Deducts gelato raw materials from the primary warehouse using the inventory picking order (FEFO/FIFO/LIFO)
/// and <see cref="StockLedgerPoster"/>. Missing stock is refused.
/// </summary>
/// <param name="items">The stock items repository.</param>
/// <param name="warehouses">The warehouses repository.</param>
/// <param name="lots">The stock lots repository.</param>
/// <param name="bins">The warehouse bins repository.</param>
/// <param name="planner">The stock allocation planner.</param>
/// <param name="poster">The stock ledger poster.</param>
public sealed class InventoryRawMaterialStockAdapter(
    IRepository<StockItem> items,
    IRepository<Warehouse> warehouses,
    IRepository<StockLot> lots,
    IRepository<WarehouseBin> bins,
    StockAllocationPlanner planner,
    StockLedgerPoster poster) : IRawMaterialStockPort
{
    /// <summary>The origin document type recorded on inventory stock movements.</summary>
    public const string OriginType = "gelato_lot";

    /// <summary>The movement type recorded on inventory stock movements.</summary>
    public const string MovementType = "production_issue";

    /// <inheritdoc/>
    public async Task IssueAsync(
        Guid stockItemId,
        decimal quantity,
        string? stockLotNumber,
        Guid gelatoLotId,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(stockItemId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.RuleViolation("The inventory item linked to the ingredient does not exist.");

        var warehouse = (await warehouses.ListAsync(_ => true, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(w => w.IsPrimary)
            .ThenBy(w => w.CreatedAt)
            .FirstOrDefault()
            ?? throw ArtisanalGelatoErrors.RuleViolation("No warehouse of the company is available for the raw material deduction.");

        Guid? lotId = null;
        if (!string.IsNullOrWhiteSpace(stockLotNumber))
        {
            var matchedLot = (await lots.ListAsync(
                l => l.StockItemId == stockItemId && l.LotNumber == stockLotNumber,
                cancellationToken).ConfigureAwait(false)).FirstOrDefault()
                ?? throw ArtisanalGelatoErrors.RuleViolation($"Raw material lot [{stockLotNumber}] is unknown in inventory.");
            lotId = matchedLot.Id;
        }

        var availableQuants = await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false);
        var filtered = lotId is null
            ? availableQuants
            : [.. availableQuants.Where(q => q.LotId == lotId)];

        var remaining = InventoryMath.Quantity(quantity);
        var shares = new List<(Guid BinId, Guid? LotId, decimal Quantity)>();

        foreach (var quant in filtered)
        {
            if (remaining <= 0m)
            {
                break;
            }

            if (!decimal.TryParse(quant.QuantityAvailable, NumberStyles.Number, CultureInfo.InvariantCulture, out var available) || available <= 0m)
            {
                continue;
            }

            var take = Math.Min(remaining, available);
            shares.Add((quant.WarehouseBinId, quant.LotId, take));
            remaining -= take;
        }

        if (remaining > 0m)
        {
            throw ArtisanalGelatoErrors.RuleViolation(
                string.Create(CultureInfo.InvariantCulture, $"Not enough stock of [{item.Sku}] in warehouse [{warehouse.Name}]: short by {remaining:0.0000}."));
        }

        var binIds = shares.Select(s => s.BinId).Distinct().ToArray();
        var binMap = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(b => b.Id);

        foreach (var (binId, movedLotId, qty) in shares)
        {
            var binBarcode = binMap.TryGetValue(binId, out var bin) ? bin.Barcode : string.Empty;
            var posting = new StockPosting(
                item,
                binId,
                binBarcode,
                warehouse.Id,
                -qty,
                0m,
                movedLotId,
                OriginType,
                gelatoLotId,
                "Gelato lot raw material consumption",
                MovementType);
            _ = await poster.PostAsync(posting, userId, cancellationToken).ConfigureAwait(false);
        }
    }
}
