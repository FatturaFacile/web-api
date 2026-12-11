// <copyright file="SupplierReturnDraftLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// A line of a return to the supplier before it is checked.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description, or <see langword="null"/> for the name of the product.</param>
/// <param name="Quantity">The quantity sent back.</param>
/// <param name="UnitCost">The unit cost, or <see langword="null"/> for the cost of the product.</param>
/// <param name="GoodsReceiptItemId">The goods receipt line the goods came in on.</param>
/// <param name="RmaLineId">The line of the return authorisation the goods came back on.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
public sealed record SupplierReturnDraftLine(
    Guid ProductId,
    string? Description,
    decimal Quantity,
    decimal? UnitCost,
    Guid? GoodsReceiptItemId,
    Guid? RmaLineId,
    string? SerialNumber,
    string? LotNumber);
