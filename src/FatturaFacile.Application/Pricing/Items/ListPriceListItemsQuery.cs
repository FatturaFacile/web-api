// <copyright file="ListPriceListItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Lists the items of a price list as a grid page, by product then minimum quantity
/// ("GET /api/v1/pricing/price-lists/{listId}/items").
/// </summary>
/// <param name="ListId">The price list.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="ProductId">The product to keep, or <see langword="null"/>.</param>
public sealed record ListPriceListItemsQuery(Guid ListId, GridRequest Grid, Guid? ProductId) : IQuery<GridResult<PriceListItemDto>>;
