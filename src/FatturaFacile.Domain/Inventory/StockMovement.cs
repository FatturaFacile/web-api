// <copyright file="StockMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One entry of the stock ledger of a catalogue product (table "stock_movements"): the stock of a product is the sum of its
/// signed movements. This is the minimal ledger the inventory API reads; the inventory module slices extend it with bins, lots,
/// serial numbers and valuation.
/// </summary>
/// <param name="productId">The product.</param>
/// <param name="type">The movement type: "in", "out" or "adjustment".</param>
/// <param name="quantity">The quantity: positive for "in" and "out", signed for "adjustment".</param>
public sealed class StockMovement(Guid productId, string type, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The type of a movement that adds stock.
    /// </summary>
    public const string In = "in";

    /// <summary>
    /// The type of a movement that removes stock.
    /// </summary>
    public const string Out = "out";

    /// <summary>
    /// The type of a movement that corrects the stock with a signed quantity.
    /// </summary>
    public const string Adjustment = "adjustment";

    /// <summary>
    /// The maximum length of a type.
    /// </summary>
    public const int TypeMaxLength = 20;

    /// <summary>
    /// The maximum length of a reference type.
    /// </summary>
    public const int ReferenceTypeMaxLength = 100;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the product.
    /// </summary>
    public Guid ProductId { get; } = productId;

    /// <summary>
    /// Gets the warehouse, if known.
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the movement type.
    /// </summary>
    public string Type { get; } = type;

    /// <summary>
    /// Gets the quantity as recorded.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; private set; }

    /// <summary>
    /// Gets the type of the document that caused the movement.
    /// </summary>
    public string? ReferenceType { get; private set; }

    /// <summary>
    /// Gets the identifier of the document that caused the movement.
    /// </summary>
    public Guid? ReferenceId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the effect of the movement on the stock: negative for an "out".
    /// </summary>
    public decimal SignedQuantity => string.Equals(Type, Out, StringComparison.Ordinal) ? -Quantity : Quantity;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Places the movement in a warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    public void AssignWarehouse(Guid? warehouseId) => WarehouseId = warehouseId;

    /// <summary>
    /// Sets the valuation and the origin of the movement.
    /// </summary>
    /// <param name="unitCost">The unit cost.</param>
    /// <param name="referenceType">The type of the originating document.</param>
    /// <param name="referenceId">The originating document.</param>
    /// <param name="notes">The notes.</param>
    public void Document(decimal unitCost, string? referenceType, Guid? referenceId, string? notes)
    {
        UnitCost = unitCost;
        ReferenceType = referenceType;
        ReferenceId = referenceId;
        Notes = notes;
    }
}
