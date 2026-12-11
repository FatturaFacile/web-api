// <copyright file="ListStockItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Lists the stock items by SKU, with the stock summed over every bin.
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, filters).</param>
/// <param name="CategoryId">The category to list, if requested.</param>
/// <param name="CategoryFilterRequested">Whether a category filter was requested.</param>
/// <param name="TrackingType">The tracking type to list, if any.</param>
/// <param name="Search">The text the SKU, name or EAN-13 barcode must contain, if any.</param>
public sealed record ListStockItemsQuery(GridRequest Grid, Guid? CategoryId, bool CategoryFilterRequested, string? TrackingType, string? Search)
    : IQuery<GridResult<StockItemDto>>;
