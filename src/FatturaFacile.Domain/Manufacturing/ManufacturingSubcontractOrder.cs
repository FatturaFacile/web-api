// <copyright file="ManufacturingSubcontractOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>Components sent to a subcontractor for a subcontracted operation.</summary>
public sealed class ManufacturingSubcontractOrder : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string SubcontractNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the production order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the subcontracted operation.</summary>
    public Guid ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the subcontractor.</summary>
    public Guid SubcontractorContactId { get; set; }

    /// <summary>Gets or sets the warehouse the components left.</summary>
    public Guid SourceWarehouseId { get; set; }

    /// <summary>Gets or sets the warehouse of the subcontractor.</summary>
    public Guid SubcontractWarehouseId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ManufacturingSubcontractStatuses.Sent;

    /// <summary>Gets or sets the quantity to process.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the good quantity received.</summary>
    public decimal ReceivedQuantity { get; set; }

    /// <summary>Gets or sets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; set; }

    /// <summary>Gets or sets the agreed cost of a processed unit.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the service cost accrued.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets when the components were sent.</summary>
    public DateTime SentAt { get; set; }

    /// <summary>Gets or sets the last receipt.</summary>
    public DateTime? ReceivedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets the quantity still at the subcontractor.</summary>
    public decimal HeldQuantity => Quantity - ReceivedQuantity - ScrappedQuantity;

    /// <summary>Gets a value indicating whether quantity is still expected back.</summary>
    public bool IsOpen => string.Equals(Status, ManufacturingSubcontractStatuses.Sent, StringComparison.Ordinal)
        || string.Equals(Status, ManufacturingSubcontractStatuses.PartiallyReceived, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
