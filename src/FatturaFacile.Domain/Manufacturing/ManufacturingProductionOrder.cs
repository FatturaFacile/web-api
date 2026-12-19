// <copyright file="ManufacturingProductionOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A production order: planned, released, in progress, completed, closed or cancelled.</summary>
public sealed class ManufacturingProductionOrder : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Planned, nothing reserved yet.</summary>
    public const string Planned = "planned";

    /// <summary>Released: components reserved and operations scheduled.</summary>
    public const string Released = "released";

    /// <summary>Material or time has been posted.</summary>
    public const string InProgress = "in_progress";

    /// <summary>No more postings expected.</summary>
    public const string Completed = "completed";

    /// <summary>Variances settled.</summary>
    public const string Closed = "closed";

    /// <summary>Cancelled before anything moved.</summary>
    public const string Cancelled = "cancelled";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order number.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the produced item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the bill of materials.</summary>
    public Guid BomId { get; set; }

    /// <summary>Gets or sets the routing.</summary>
    public Guid? RoutingId { get; set; }

    /// <summary>Gets or sets the project the order is produced for.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the sales order.</summary>
    public Guid? SalesOrderId { get; set; }

    /// <summary>Gets or sets the component warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the output warehouse.</summary>
    public Guid? ReceiptWarehouseId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Planned;

    /// <summary>Gets or sets the quantity to produce.</summary>
    public decimal TargetQuantity { get; set; }

    /// <summary>Gets or sets the quantity received.</summary>
    public decimal CompletedQuantity { get; set; }

    /// <summary>Gets or sets the quantity scrapped.</summary>
    public decimal ScrappedQuantity { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "PCS";

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly PlannedStartDate { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly PlannedEndDate { get; set; }

    /// <summary>Gets or sets the actual start.</summary>
    public DateTime? ActualStartDate { get; set; }

    /// <summary>Gets or sets the actual end.</summary>
    public DateTime? ActualEndDate { get; set; }

    /// <summary>Gets or sets the frozen standard material cost of a unit.</summary>
    public decimal StdUnitMaterialCost { get; set; }

    /// <summary>Gets or sets the frozen standard labour cost of a unit.</summary>
    public decimal StdUnitLaborCost { get; set; }

    /// <summary>Gets or sets the frozen standard overhead cost of a unit.</summary>
    public decimal StdUnitOverheadCost { get; set; }

    /// <summary>Gets or sets the frozen standard subcontracting cost of a unit.</summary>
    public decimal StdUnitSubcontractCost { get; set; }

    /// <summary>Gets or sets the material charged to work in progress.</summary>
    public decimal ActualMaterialCost { get; set; }

    /// <summary>Gets or sets the labour charged.</summary>
    public decimal ActualLaborCost { get; set; }

    /// <summary>Gets or sets the overhead charged.</summary>
    public decimal ActualOverheadCost { get; set; }

    /// <summary>Gets or sets the subcontracting charged.</summary>
    public decimal ActualSubcontractCost { get; set; }

    /// <summary>Gets or sets the value the output receipts took out of work in progress.</summary>
    public decimal ReceivedValue { get; set; }

    /// <summary>Gets or sets the total standard cost.</summary>
    public decimal StandardCostTotal { get; set; }

    /// <summary>Gets or sets the total actual cost at the close.</summary>
    public decimal ActualCostTotal { get; set; }

    /// <summary>Gets or sets the settled variance.</summary>
    public decimal VarianceTotal { get; set; }

    /// <summary>Gets or sets the settled material variance.</summary>
    public decimal MaterialVariance { get; set; }

    /// <summary>Gets or sets the settled labour variance.</summary>
    public decimal LaborVariance { get; set; }

    /// <summary>Gets or sets the settled overhead variance.</summary>
    public decimal OverheadVariance { get; set; }

    /// <summary>Gets or sets the settled subcontracting variance.</summary>
    public decimal SubcontractVariance { get; set; }

    /// <summary>Gets or sets the variance journal entry.</summary>
    public Guid? VarianceJournalEntryId { get; set; }

    /// <summary>Gets or sets the optimistic concurrency version.</summary>
    public int LockVersion { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets when the order was released.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>Gets or sets who released the order.</summary>
    public Guid? ReleasedBy { get; set; }

    /// <summary>Gets or sets when the order was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed the order.</summary>
    public Guid? ClosedBy { get; set; }

    /// <summary>Gets a value indicating whether the order accepts issues, confirmations and receipts.</summary>
    public bool IsOpen => string.Equals(Status, Released, StringComparison.Ordinal) || string.Equals(Status, InProgress, StringComparison.Ordinal);

    /// <summary>Gets the frozen standard cost of one unit.</summary>
    public decimal StandardUnitCost => StdUnitMaterialCost + StdUnitLaborCost + StdUnitOverheadCost + StdUnitSubcontractCost;

    /// <summary>Gets the actual cost charged so far.</summary>
    public decimal ActualCost => ActualMaterialCost + ActualLaborCost + ActualOverheadCost + ActualSubcontractCost;

    /// <summary>Gets the balance left in work in progress.</summary>
    public decimal WipBalance => ActualCost - ReceivedValue;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
