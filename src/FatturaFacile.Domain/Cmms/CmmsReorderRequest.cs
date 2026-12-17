// <copyright file="CmmsReorderRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>A request to buy a spare part that fell under its threshold or was asked for by hand.</summary>
public sealed class CmmsReorderRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number, unique in the tenant.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the spare part.</summary>
    public Guid SparePartId { get; set; }

    /// <summary>Gets or sets the catalogue product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the quantity to buy.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CmmsReorderVocabulary.Pending;

    /// <summary>Gets or sets what raised the request.</summary>
    public string Trigger { get; set; } = CmmsReorderVocabulary.ManualTrigger;

    /// <summary>Gets or sets the work order whose consumption raised the request.</summary>
    public Guid? WorkOrderId { get; set; }

    /// <summary>Gets or sets the purchase requisition created on approval.</summary>
    public Guid? PurchaseRequisitionId { get; set; }

    /// <summary>Gets or sets the user who asked.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets the user who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the time of the decision.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
