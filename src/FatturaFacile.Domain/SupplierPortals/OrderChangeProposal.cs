// <copyright file="OrderChangeProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The changes a supplier proposes on one of its purchase orders; one open proposal per order.</summary>
public sealed class OrderChangeProposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the purchase order.</summary>
    public Guid PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the status: PENDING, APPROVED, REJECTED or WITHDRAWN.</summary>
    public string Status { get; set; } = "PENDING";

    /// <summary>Gets or sets the note of the supplier on the whole proposal.</summary>
    public string? HeaderNote { get; set; }

    /// <summary>Gets or sets the portal user who sent it; empty for a guest session.</summary>
    public Guid? RequestedByUserId { get; set; }

    /// <summary>Gets or sets when it was sent.</summary>
    public DateTime SubmittedAt { get; set; }

    /// <summary>Gets or sets the net total of the order when the proposal was sent.</summary>
    public decimal OriginalTotalNet { get; set; }

    /// <summary>Gets or sets the net total the order would have.</summary>
    public decimal ProposedTotalNet { get; set; }

    /// <summary>Gets or sets the buyer who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when the buyer decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the reason or note of the buyer.</summary>
    public string? DecisionReason { get; set; }

    /// <summary>Gets or sets when the supplier took it back.</summary>
    public DateTime? WithdrawnAt { get; set; }

    /// <summary>Gets or sets the order confirmation written by the approval.</summary>
    public Guid? ConfirmationId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
