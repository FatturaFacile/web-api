// <copyright file="PurchaseOrderVirtualStockMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A booking of the virtual warehouse of a dropshipment (table "purchase_order_virtual_stock_movements"): the goods the
/// supplier delivered go in from the supplier and out to the customer, valued at the cost of the order and without a physical
/// location.
/// </summary>
/// <param name="dropshipId">The dropshipment.</param>
/// <param name="purchaseOrderLineId">The order line the goods belong to.</param>
/// <param name="direction">The direction: "in" or "out".</param>
/// <param name="movedAt">The moment of the movement.</param>
public sealed class PurchaseOrderVirtualStockMovement(Guid dropshipId, Guid purchaseOrderLineId, string direction, DateTime movedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The direction of the booking that receives the goods from the supplier.
    /// </summary>
    public const string In = "in";

    /// <summary>
    /// The direction of the booking that sends the goods to the customer.
    /// </summary>
    public const string Out = "out";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dropshipment.
    /// </summary>
    public Guid DropshipId { get; } = dropshipId;

    /// <summary>
    /// Gets the order line the goods belong to.
    /// </summary>
    public Guid PurchaseOrderLineId { get; } = purchaseOrderLineId;

    /// <summary>
    /// Gets the direction: "in" or "out".
    /// </summary>
    public string Direction { get; } = CatalogText.Required(direction, 10, nameof(direction));

    /// <summary>
    /// Gets the quantity in the base unit.
    /// </summary>
    public decimal QuantityBase { get; private set; }

    /// <summary>
    /// Gets the base unit of measure.
    /// </summary>
    public string? BaseUom { get; private set; }

    /// <summary>
    /// Gets the cost of a base unit in the accounting currency.
    /// </summary>
    public decimal UnitCostBase { get; private set; }

    /// <summary>
    /// Gets the value of the movement.
    /// </summary>
    public decimal ValuedAmount { get; private set; }

    /// <summary>
    /// Gets the moment of the movement.
    /// </summary>
    public DateTime MovedAt { get; } = movedAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the quantity and the value of the movement.
    /// </summary>
    /// <param name="quantityBase">The quantity in the base unit.</param>
    /// <param name="baseUom">The base unit of measure, or <see langword="null"/>.</param>
    /// <param name="unitCostBase">The cost of a base unit in the accounting currency.</param>
    /// <param name="valuedAmount">The value of the movement.</param>
    public void Value(decimal quantityBase, string? baseUom, decimal unitCostBase, decimal valuedAmount)
    {
        QuantityBase = quantityBase;
        BaseUom = CatalogText.Optional(baseUom, 20, nameof(baseUom));
        UnitCostBase = unitCostBase;
        ValuedAmount = valuedAmount;
    }
}
