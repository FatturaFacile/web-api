// <copyright file="PriceListProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Builds the response of a price list, with or without its items.
/// </summary>
public static class PriceListProjection
{
    /// <summary>
    /// Maps a price list and its items (ordered by product, then minimum quantity).
    /// </summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="priceList">The price list.</param>
    /// <param name="items">The items of the list, in any order.</param>
    /// <returns>The response with the items.</returns>
    public static PriceListDto Assemble(IMapper mapper, PriceList priceList, IEnumerable<PriceListItem> items)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(priceList);
        ArgumentNullException.ThrowIfNull(items);
        var ordered = items
            .OrderBy(i => i.ProductId)
            .ThenBy(i => i.MinQuantity)
            .Select(mapper.Map<PriceListItemDto>)
            .ToList();
        return mapper.Map<PriceListDto>(priceList) with { Items = ordered };
    }
}
