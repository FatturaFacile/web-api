// <copyright file="ConsignmentStockMover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The physical stock of the virtual warehouses. A product that has no stock item is not tracked and moves nothing.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="resolver">The default bins.</param>
/// <param name="transfers">The transfers between bins.</param>
/// <param name="poster">The stock postings.</param>
/// <param name="guard">The stock freeze guard.</param>
/// <param name="texts">The texts.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one mover, injected.")]
public sealed class ConsignmentStockMover(
    IRepository<Warehouse> warehouses,
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    WarehouseBinResolver resolver,
    StockTransferExecutor transfers,
    StockLedgerPoster poster,
    StockMovementGuard guard,
    ConsignmentTexts texts,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const string Origin = "consignment_agreement";

    /// <summary>The virtual warehouse of a partner, created on first use.</summary>
    /// <param name="partner">The partner.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse.</returns>
    public Task<Warehouse> ProvisionAsync(Contact partner, string direction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(partner);
        return ProvisionCoreAsync(partner, direction, cancellationToken);
    }

    /// <summary>Moves goods from a warehouse to another one.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="source">The source warehouse.</param>
    /// <param name="destination">The destination warehouse.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task TransferAsync(Guid productId, Guid source, Warehouse destination, decimal quantity, Guid agreementId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destination);
        return TransferCoreAsync(productId, source, destination, quantity, agreementId, cancellationToken);
    }

    /// <summary>Loads the goods of a supplier into their virtual warehouse.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitCost">The unit cost.</param>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReceiveAsync(Guid productId, Warehouse warehouse, decimal quantity, decimal unitCost, Guid agreementId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return ReceiveCoreAsync(productId, warehouse, quantity, unitCost, agreementId, cancellationToken);
    }

    /// <summary>Takes goods out of a virtual warehouse (consumption, or return to a supplier).</summary>
    /// <param name="productId">The product.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="originId">The declaration or the agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task DischargeAsync(Guid productId, Guid warehouseId, decimal quantity, Guid originId, CancellationToken cancellationToken)
    {
        var item = await ItemOfAsync(productId, cancellationToken).ConfigureAwait(false);
        if (item is null)
        {
            return;
        }

        foreach (var (bin, lotId, take) in await PickAsync(item, warehouseId, quantity, cancellationToken).ConfigureAwait(false))
        {
            await guard.EnsureAsync([bin], cancellationToken).ConfigureAwait(false);
            var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouseId, -take, 0m, lotId, Origin, originId, Notes: null, "consignment_consumption");
            _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<StockItem?> ItemOfAsync(Guid productId, CancellationToken cancellationToken)
    {
        Guid? wanted = productId;
        var rows = await items.ListAsync(i => i.ProductId == wanted, cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(i => i.Id).FirstOrDefault();
    }

    private async Task<IReadOnlyList<(WarehouseBin Bin, Guid? LotId, decimal Quantity)>> PickAsync(
        StockItem item,
        Guid warehouseId,
        decimal quantity,
        CancellationToken cancellationToken)
    {
        Guid[] binIds = [.. await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false)];
        var itemId = item.Id;
        var rows = await quants.ListAsync(q => q.StockItemId == itemId && binIds.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false);
        var left = quantity;
        var picks = new List<(WarehouseBin Bin, Guid? LotId, decimal Quantity)>();
        foreach (var quant in rows.Where(q => q.QuantityAvailable > 0m).OrderBy(q => q.LotId.HasValue).ThenBy(q => q.Id))
        {
            if (left <= 0m)
            {
                break;
            }

            var take = Math.Min(left, quant.QuantityAvailable);
            var bin = await bins.GetByIdAsync(quant.WarehouseBinId, cancellationToken).ConfigureAwait(false);
            if (bin is null)
            {
                continue;
            }

            picks.Add((bin, quant.LotId, take));
            left -= take;
        }

        return left > 0m
            ? throw ConsignmentViolations.Rule("STOCK_MOVEMENT_REFUSED", ("reason", string.Create(CultureInfo.InvariantCulture, $"{item.Sku}: {quantity - left:0.####}/{quantity:0.####}")))
            : picks;
    }

    private async Task<Warehouse> ProvisionCoreAsync(Contact partner, string direction, CancellationToken cancellationToken)
    {
        var outbound = ConsignmentRules.IsOutbound(direction);
        var type = outbound ? "customer_consignment" : "vendor_consignment";
        Guid? partnerId = partner.Id;
        var existing = await warehouses.ListAsync(w => w.WarehouseType == type && w.OwnerContactId == partnerId, cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return existing[0];
        }

        var name = await texts.TextAsync(
            outbound ? "WAREHOUSE.AT_CUSTOMER" : "WAREHOUSE.OF_SUPPLIER",
            cancellationToken,
            ("partner", ConsignmentViews.NameOf(partner))).ConfigureAwait(false);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(partner.Id.ToString("N") + "|" + type)))[..8];
        var warehouse = new Warehouse("CS-" + hash, name.Length > 100 ? name[..100] : name);
        warehouse.AssignTenant(tenantProvider.TenantId);
        warehouse.SetOperations(type, outbound ? Warehouse.CompanyOwner : "vendor", pickingStrategy: null, isVirtual: true, assignedUserId: null, partnerId);
        await warehouses.AddAsync(warehouse, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return warehouse;
    }

    private async Task TransferCoreAsync(Guid productId, Guid source, Warehouse destination, decimal quantity, Guid agreementId, CancellationToken cancellationToken)
    {
        var item = await ItemOfAsync(productId, cancellationToken).ConfigureAwait(false);
        if (item is null)
        {
            return;
        }

        var target = await resolver.DefaultAsync(destination, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var (bin, _, take) in await PickAsync(item, source, quantity, cancellationToken).ConfigureAwait(false))
        {
            var move = new StockTransfer(item, bin, target, source, take, LotId: null, UnitCost: 0m, StockMovement.InternalTransfer, Origin, agreementId, Notes: null);
            _ = await transfers.ExecuteAsync(move, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ReceiveCoreAsync(Guid productId, Warehouse warehouse, decimal quantity, decimal unitCost, Guid agreementId, CancellationToken cancellationToken)
    {
        var item = await ItemOfAsync(productId, cancellationToken).ConfigureAwait(false);
        if (item is null)
        {
            return;
        }

        var bin = await resolver.DefaultAsync(warehouse, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await guard.EnsureAsync([bin], cancellationToken).ConfigureAwait(false);
        var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouse.Id, quantity, unitCost, LotId: null, Origin, agreementId, Notes: null, "consignment_receipt");
        _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
