// <copyright file="DeleteStockItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Handles <see cref="DeleteStockItemCommand"/> (the legacy "StockItemController::destroy"). An item that has stock, movements or count
/// lines is kept (422): deactivate it instead.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="countLines">The count lines.</param>
public sealed class DeleteStockItemCommandHandler(
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    IRepository<StockMovement> movements,
    IRepository<InventoryCountLine> countLines)
    : IRequestHandler<DeleteStockItemCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteStockItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteStockItemCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), command.Id);
        var id = item.Id;
        var inUse = await quants.AnyAsync(q => q.StockItemId == id, cancellationToken).ConfigureAwait(false)
            || await movements.AnyAsync(m => m.StockItemId == id, cancellationToken).ConfigureAwait(false)
            || await countLines.AnyAsync(l => l.StockItemId == id, cancellationToken).ConfigureAwait(false);
        if (inUse)
        {
            throw InventoryErrors.ItemHasHistory();
        }

        items.Remove(item);
        return true;
    }
}
