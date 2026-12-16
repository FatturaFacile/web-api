// <copyright file="ItemReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>The records an item refers to.</summary>
/// <param name="stockItems">The inventory items.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class ItemReferences(IRepository<StockItem> stockItems, IRepository<Warehouse> warehouses)
{
    /// <summary>Checks that the referenced records exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, ItemFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CheckAsyncCoreAsync(failures, body, cancellationToken);
    }

    /// <summary>Links the inventory item and takes its product.</summary>
    /// <param name="item">The item.</param>
    /// <param name="stockItemId">The sent inventory item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LinkStockItemAsync(ManufacturingItem item, Optional<Guid?> stockItemId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return LinkStockItemAsyncCoreAsync(item, stockItemId, cancellationToken);
    }

    private async Task CheckAsyncCoreAsync(ICollection<ValidationFailure> failures, ItemFields body, CancellationToken cancellationToken)
    {
        if (body.StockItemId.Value is { } stockItemId && !await stockItems.AnyAsync(s => s.Id == stockItemId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "stock_item_id");
        }

        if (body.DefaultWarehouseId.Value is { } warehouseId && !await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "default_warehouse_id");
        }
    }

    private async Task LinkStockItemAsyncCoreAsync(ManufacturingItem item, Optional<Guid?> stockItemId, CancellationToken cancellationToken)
    {
        if (!stockItemId.HasValue)
        {
            return;
        }

        item.StockItemId = stockItemId.Value;
        item.ProductId = stockItemId.Value is { } id
            ? (await stockItems.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.ProductId
            : null;
    }
}
