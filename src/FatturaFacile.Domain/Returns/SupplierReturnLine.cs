// <copyright file="SupplierReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A product line of a return to the supplier, optionally tied to the goods receipt line it came in on (table
/// "returns_supplier_return_lines"; Laravel "SupplierReturnLine").
/// </summary>
/// <param name="supplierReturnId">The return.</param>
/// <param name="productId">The product.</param>
/// <param name="description">The description.</param>
/// <param name="quantity">The quantity sent back.</param>
/// <param name="unitCost">The unit cost.</param>
public sealed class SupplierReturnLine(Guid supplierReturnId, Guid productId, string description, decimal quantity, decimal unitCost) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the description.</summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>The maximum length of a serial or lot number.</summary>
    public const int IdentifierMaxLength = 100;

    /// <summary>The largest quantity of a line.</summary>
    public const decimal MaxQuantity = 99_999_999m;

    /// <summary>The largest unit cost of a line.</summary>
    public const decimal MaxUnitCost = 9_999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid SupplierReturnId { get; } = supplierReturnId;

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the description.</summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>Gets the quantity sent back.</summary>
    public decimal Quantity { get; } = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; } = unitCost >= 0 ? unitCost : throw new ArgumentOutOfRangeException(nameof(unitCost), unitCost, "The unit cost cannot be negative.");

    /// <summary>Gets the goods receipt line the goods came in on.</summary>
    public Guid? GoodsReceiptItemId { get; private set; }

    /// <summary>Gets the line of the return authorisation the goods came back on.</summary>
    public Guid? RmaLineId { get; private set; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the stock movement that took the goods out of the warehouse.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the lines of the documents the goods come from.
    /// </summary>
    /// <param name="goodsReceiptItemId">The goods receipt line.</param>
    /// <param name="rmaLineId">The line of the return authorisation.</param>
    public void SetSources(Guid? goodsReceiptItemId, Guid? rmaLineId)
    {
        GoodsReceiptItemId = goodsReceiptItemId;
        RmaLineId = rmaLineId;
    }

    /// <summary>
    /// Sets the unit and the batch.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotNumber">The lot number.</param>
    public void SetDetails(string? serialNumber, string? lotNumber)
    {
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
    }

    /// <summary>
    /// Records the stock movement that took the goods out of the warehouse.
    /// </summary>
    /// <param name="stockMovementId">The stock movement, or <see langword="null"/> when the product moves no stock.</param>
    public void RecordShipment(Guid? stockMovementId) => StockMovementId = stockMovementId;
}
