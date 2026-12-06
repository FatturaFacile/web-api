// <copyright file="ListGoodsReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Lists the goods receipts ("GET /api/v1/purchases/goods-receipts"): newest receipt date first unless the grid sorts
/// differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListGoodsReceiptsQuery(GridRequest Grid) : IQuery<GridResult<GoodsReceiptDto>>;
