// <copyright file="SupplierReturnLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// A line of a return to the supplier (Laravel "SupplierReturnResource" lines).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity sent back.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="GoodsReceiptItemId">The goods receipt line the goods came in on.</param>
/// <param name="RmaLineId">The line of the return authorisation the goods came back on.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="StockMovementId">The stock movement that took the goods out of the warehouse.</param>
public sealed record SupplierReturnLineDto(
    Guid Id,
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal UnitCost,
    Guid? GoodsReceiptItemId,
    Guid? RmaLineId,
    string? SerialNumber,
    string? LotNumber,
    Guid? StockMovementId)
{
    /// <summary>
    /// Builds the view of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The view.</returns>
    public static SupplierReturnLineDto From(SupplierReturnLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new SupplierReturnLineDto(
            line.Id,
            line.ProductId,
            line.Description,
            line.Quantity,
            line.UnitCost,
            line.GoodsReceiptItemId,
            line.RmaLineId,
            line.SerialNumber,
            line.LotNumber,
            line.StockMovementId);
    }
}
