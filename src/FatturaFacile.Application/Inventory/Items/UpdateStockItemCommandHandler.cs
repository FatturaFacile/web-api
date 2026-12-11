// <copyright file="UpdateStockItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Handles <see cref="UpdateStockItemCommand"/> (the legacy "StockItemController::update").
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="quants">The stock quants.</param>
public sealed class UpdateStockItemCommandHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories, IRepository<StockQuant> quants)
    : IRequestHandler<UpdateStockItemCommand, StockItemDto>
{
    /// <inheritdoc/>
    public Task<StockItemDto> Handle(UpdateStockItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockItemDto> HandleCoreAsync(UpdateStockItemCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), command.Id);
        if (command.Sku.HasValue)
        {
            var sku = command.Sku.Value;
            var id = item.Id;
            if (await items.AnyAsync(i => i.Sku == sku && i.Id != id, cancellationToken).ConfigureAwait(false))
            {
                throw InventoryErrors.SkuTaken();
            }
        }

        StockItemApplier.Apply(item, command);
        items.Update(item);
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        var stock = await quants.ListAsync(q => q.StockItemId == item.Id, cancellationToken).ConfigureAwait(false);
        return StockItemDto.From(item, category, stock, includeQuants: false);
    }
}
