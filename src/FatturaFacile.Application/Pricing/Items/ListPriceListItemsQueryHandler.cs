// <copyright file="ListPriceListItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Handles <see cref="ListPriceListItemsQuery"/> (Laravel "PriceListItemController::index"): the price list must be visible
/// to the tenant, its items are paged by product then minimum quantity.
/// </summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="items">The price list items.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPriceListItemsQueryHandler(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> items,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListPriceListItemsQuery, GridResult<PriceListItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PriceListItemDto>> Handle(ListPriceListItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PriceListItemDto>> HandleCoreAsync(ListPriceListItemsQuery request, CancellationToken cancellationToken)
    {
        var list = await priceLists.GetByIdAsync(request.ListId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceList), request.ListId);
        var listId = list.Id;
        var source = items.Query().Where(i => i.PriceListId == listId);
        if (request.ProductId is { } product)
        {
            source = source.Where(i => i.ProductId == product);
        }

        var ordered = source.OrderBy(i => i.ProductId).ThenBy(i => i.MinQuantity);
        var result = await gridQuery.ExecuteAsync(ordered, PriceListItemGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PriceListItemDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<PriceListItemDto>([.. page.Items.Select(mapper.Map<PriceListItemDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
