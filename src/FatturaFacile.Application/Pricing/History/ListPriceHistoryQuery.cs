// <copyright file="ListPriceHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.History;

/// <summary>
/// Lists the price history as a grid page, newest change first ("GET /api/v1/pricing/price-history").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="PriceListId">The price list to keep, or <see langword="null"/>.</param>
/// <param name="PriceListItemId">The price list item to keep, or <see langword="null"/>.</param>
/// <param name="ProductId">The product to keep, or <see langword="null"/>.</param>
public sealed record ListPriceHistoryQuery(GridRequest Grid, Guid? PriceListId, Guid? PriceListItemId, Guid? ProductId)
    : IQuery<GridResult<PriceListHistoryDto>>;
