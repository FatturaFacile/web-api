// <copyright file="CreateStockItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Handles <see cref="CreateStockItemCommand"/> (the legacy "StockItemController::store"). A SKU another item of the tenant uses is
/// a 422.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
public sealed class CreateStockItemCommandHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories)
    : IRequestHandler<CreateStockItemCommand, StockItemDto>
{
    /// <inheritdoc/>
    public Task<StockItemDto> Handle(CreateStockItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockItemDto> HandleCoreAsync(CreateStockItemCommand command, CancellationToken cancellationToken)
    {
        var sku = command.Sku.Value!;
        if (await items.AnyAsync(i => i.Sku == sku, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.SkuTaken();
        }

        var item = new StockItem(command.CategoryId.Value!.Value, sku, command.Name.Value!);
        StockItemApplier.Apply(item, command);
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        return StockItemDto.From(item, category, [], includeQuants: false);
    }
}
