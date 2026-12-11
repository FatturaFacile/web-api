// <copyright file="ListStockLotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Lists the stock lots, those that expire first at the top.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="StockItemId">The item filter.</param>
/// <param name="StockItemRequested">Whether the client sent the item filter.</param>
/// <param name="SupplierId">The supplier filter.</param>
/// <param name="SupplierRequested">Whether the client sent the supplier filter.</param>
/// <param name="LotLevel">The lot level filter.</param>
/// <param name="IsQuarantined">The quarantine flag filter, or <see langword="null"/> when the client sent none.</param>
/// <param name="ComplianceStatus">The compliance status filter ("expired" also finds the released lots past their expiry).</param>
/// <param name="ExpiringWithinDays">Keeps the lots that expire within this many days (expired ones included).</param>
/// <param name="Search">Text to find in the lot number, supplier lot number, CoA reference, SKU or item name.</param>
public sealed record ListStockLotsQuery(
    GridRequest Grid,
    Guid? StockItemId,
    bool StockItemRequested,
    Guid? SupplierId,
    bool SupplierRequested,
    string? LotLevel,
    bool? IsQuarantined,
    string? ComplianceStatus,
    int? ExpiringWithinDays,
    string? Search) : IQuery<GridResult<StockLotDto>>;
