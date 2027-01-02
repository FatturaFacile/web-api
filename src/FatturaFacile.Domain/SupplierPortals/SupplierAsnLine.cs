// <copyright file="SupplierAsnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>
/// A line of a shipping notice against an order line.
/// </summary>
public sealed class SupplierAsnLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets or sets the notice.
    /// </summary>
    public Guid AsnId { get; set; }

    /// <summary>
    /// Gets or sets the position.
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// Gets or sets the order line.
    /// </summary>
    public Guid PurchaseOrderLineId { get; set; }

    /// <summary>
    /// Gets or sets the stock item.
    /// </summary>
    public Guid? StockItemId { get; set; }

    /// <summary>
    /// Gets or sets the article code.
    /// </summary>
    public string? ItemSku { get; set; }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the unit of measure.
    /// </summary>
    public string? Uom { get; set; }

    /// <summary>
    /// Gets or sets the shipped quantity.
    /// </summary>
    public decimal QuantityShipped { get; set; }

    /// <summary>
    /// Gets or sets the received quantity.
    /// </summary>
    public decimal QuantityReceived { get; set; }

    /// <summary>
    /// Gets or sets the lot.
    /// </summary>
    public string? SupplierLotNumber { get; set; }

    /// <summary>
    /// Gets or sets the production date.
    /// </summary>
    public DateOnly? ProductionDate { get; set; }

    /// <summary>
    /// Gets or sets the expiry date.
    /// </summary>
    public DateOnly? LotExpiryDate { get; set; }

    /// <summary>
    /// Gets or sets the notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
