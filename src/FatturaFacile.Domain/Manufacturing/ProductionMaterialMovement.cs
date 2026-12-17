// <copyright file="ProductionMaterialMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The manufacturing side of a stock movement of a production order.</summary>
public sealed class ProductionMaterialMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>A component issued by hand.</summary>
    public const string Issue = "issue";

    /// <summary>A component consumed automatically.</summary>
    public const string Backflush = "backflush";

    /// <summary>Output received into stock.</summary>
    public const string Receipt = "receipt";

    /// <summary>Components sent to a subcontractor.</summary>
    public const string SubcontractSend = "subcontract_send";

    /// <summary>Components consumed at a subcontractor.</summary>
    public const string SubcontractConsume = "subcontract_consume";

    /// <summary>Components returned by a subcontractor.</summary>
    public const string SubcontractReturn = "subcontract_return";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the component line.</summary>
    public Guid? ProductionOrderLineId { get; set; }

    /// <summary>Gets or sets the movement type.</summary>
    public string MovementType { get; set; } = Issue;

    /// <summary>Gets or sets the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit cost.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the value.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets the first stock movement.</summary>
    public Guid? StockMovementId { get; set; }

    /// <summary>Gets or sets the lot, when a single one moved.</summary>
    public Guid? LotId { get; set; }

    /// <summary>Gets or sets the serial numbers received.</summary>
    public IList<Guid> SerialNumberIds { get; set; } = [];

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
