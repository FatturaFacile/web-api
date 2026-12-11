// <copyright file="PreparedSupplierReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// A line of a return to the supplier that was checked and priced.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity sent back, to four decimals.</param>
/// <param name="UnitCost">The unit cost, to four decimals.</param>
/// <param name="GoodsReceiptItemId">The goods receipt line the goods came in on.</param>
/// <param name="RmaLineId">The line of the return authorisation the goods came back on.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
public sealed record PreparedSupplierReturnLine(
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal UnitCost,
    Guid? GoodsReceiptItemId,
    Guid? RmaLineId,
    string? SerialNumber,
    string? LotNumber)
{
    /// <summary>
    /// Builds the line of a return to the supplier.
    /// </summary>
    /// <param name="supplierReturnId">The return.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The line.</returns>
    public SupplierReturnLine ToLine(Guid supplierReturnId, Guid? tenantId)
    {
        var line = new SupplierReturnLine(supplierReturnId, ProductId, Description, Quantity, UnitCost);
        line.AssignTenant(tenantId);
        line.SetSources(GoodsReceiptItemId, RmaLineId);
        line.SetDetails(SerialNumber, LotNumber);
        return line;
    }
}
