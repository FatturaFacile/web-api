// <copyright file="ManufacturingMrpPlannedOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A make order or purchase suggestion proposed by MRP.</summary>
public sealed class ManufacturingMrpPlannedOrder : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of an open planned order.</summary>
    public const string Planned = "planned";

    /// <summary>The status after conversion into a document.</summary>
    public const string Converted = "converted";

    /// <summary>The status of an open order replaced by a later run.</summary>
    public const string Superseded = "superseded";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string PlannedOrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the run.</summary>
    public Guid MrpRunId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the type, "make" or "buy".</summary>
    public string OrderType { get; set; } = "make";

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the part of the quantity covering a shortfall.</summary>
    public decimal NetRequirement { get; set; }

    /// <summary>Gets or sets the low-level code of the item.</summary>
    public int BomLevel { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "PCS";

    /// <summary>Gets or sets the start date.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Planned;

    /// <summary>Gets or sets the bill of materials of a make order.</summary>
    public Guid? BomId { get; set; }

    /// <summary>Gets or sets the routing of a make order.</summary>
    public Guid? RoutingId { get; set; }

    /// <summary>Gets or sets the production order it became.</summary>
    public Guid? ConvertedOrderId { get; set; }

    /// <summary>Gets or sets the type of the procurement document of a suggestion.</summary>
    public string? ProcurementDocumentType { get; set; }

    /// <summary>Gets or sets the procurement document of a suggestion.</summary>
    public Guid? ProcurementDocumentId { get; set; }

    /// <summary>Gets or sets who converted it.</summary>
    public Guid? ConvertedBy { get; set; }

    /// <summary>Gets or sets when it was converted.</summary>
    public DateTime? ConvertedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
