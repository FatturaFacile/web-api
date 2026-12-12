// <copyright file="ListValuationConfigQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="ListValuationConfigQuery"/>.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListValuationConfigQueryHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories, IGridQuery gridQuery)
    : IRequestHandler<ListValuationConfigQuery, GridResult<ValuationConfigRowDto>>
{
    /// <summary>
    /// Builds the row of an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="categoryMethod">The stored method of its category.</param>
    /// <returns>The row.</returns>
    public static ValuationConfigRowDto Row(StockItem item, string? categoryMethod)
    {
        ArgumentNullException.ThrowIfNull(item);
        var (method, source) = ValuationMethods.Effective(item.ValuationMethod, categoryMethod);
        return new ValuationConfigRowDto(item.Id, item.Sku, item.CategoryId, ValuationMethods.Normalize(categoryMethod), ValuationMethods.Normalize(item.ValuationMethod), method, source);
    }

    /// <inheritdoc/>
    public Task<GridResult<ValuationConfigRowDto>> Handle(ListValuationConfigQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ValuationConfigRowDto>> HandleCoreAsync(ListValuationConfigQuery request, CancellationToken cancellationToken)
    {
        var query = items.Query();
        if (request.ItemId is { } itemId)
        {
            query = query.Where(i => i.Id == itemId);
        }

        if (request.CategoryId is { } categoryId)
        {
            query = query.Where(i => i.CategoryId == categoryId);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(i => i.Sku).ThenBy(i => i.Id), ValuationConfigListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        var rows = page.Page is { } current ? current.Items : [];
        var categoryIds = rows.Select(i => i.CategoryId).Distinct().ToList();
        var methods = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.ValuationMethod);
        return page.Map(i => Row(i, methods.GetValueOrDefault(i.CategoryId)));
    }
}
