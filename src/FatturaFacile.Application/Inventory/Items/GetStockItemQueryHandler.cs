// <copyright file="GetStockItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Handles <see cref="GetStockItemQuery"/> (the legacy "StockItemController::show").
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="quants">The stock quants.</param>
public sealed class GetStockItemQueryHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories, IRepository<StockQuant> quants)
    : IRequestHandler<GetStockItemQuery, StockItemDto>
{
    /// <inheritdoc/>
    public Task<StockItemDto> Handle(GetStockItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockItemDto> HandleCoreAsync(GetStockItemQuery query, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), query.Id);
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        var stock = await quants.ListAsync(q => q.StockItemId == query.Id, cancellationToken).ConfigureAwait(false);
        return StockItemDto.From(item, category, stock, includeQuants: true);
    }
}
