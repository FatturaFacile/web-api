// <copyright file="SupplierReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// A line of the body of a return to the supplier.
/// </summary>
public sealed record SupplierReturnLineInput
{
    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the description (default the name of the product).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the quantity sent back.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit cost (default the cost of the product).</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the goods receipt line the goods came in on.</summary>
    public Optional<Guid?> GoodsReceiptItemId { get; init; }

    /// <summary>Gets the line of the return authorisation the goods came back on.</summary>
    public Optional<Guid?> RmaLineId { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>
    /// Builds the line the preparation of a return reads.
    /// </summary>
    /// <returns>The line.</returns>
    public SupplierReturnDraftLine ToDraft() =>
        new(ProductId.Value ?? Guid.Empty, Description.Value, Quantity.Value ?? 0m, UnitCost.Value, GoodsReceiptItemId.Value, RmaLineId.Value, SerialNumber.Value, LotNumber.Value);
}
