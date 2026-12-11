// <copyright file="ListGoodsReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Lists the goods receipts as a grid page, latest arrival first ("GET /api/v1/goods-receipts").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="ReceiptNumber">Part of the receipt number, or <see langword="null"/>.</param>
/// <param name="SupplierDdtNumber">Part of the supplier delivery note number, or <see langword="null"/>.</param>
/// <param name="PoNumber">Part of the purchase order number, or <see langword="null"/>.</param>
/// <param name="SupplierId">The supplier to keep, or <see langword="null"/>.</param>
/// <param name="WarehouseId">The warehouse to keep, or <see langword="null"/>.</param>
/// <param name="Status">The status to keep, or <see langword="null"/>.</param>
/// <param name="PackageCondition">The package condition to keep, or <see langword="null"/>.</param>
/// <param name="ArrivalFrom">The first arrival day to keep ("yyyy-MM-dd"), or <see langword="null"/>.</param>
/// <param name="ArrivalTo">The last arrival day to keep ("yyyy-MM-dd"), or <see langword="null"/>.</param>
public sealed record ListGoodsReceiptsQuery(
    GridRequest Grid,
    string? ReceiptNumber,
    string? SupplierDdtNumber,
    string? PoNumber,
    string? SupplierId,
    string? WarehouseId,
    string? Status,
    string? PackageCondition,
    string? ArrivalFrom,
    string? ArrivalTo) : IQuery<GridResult<GoodsReceiptDto>>;
