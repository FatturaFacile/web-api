// <copyright file="OrderChangeProposalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The current and the proposed values of one order line of a change proposal.</summary>
public sealed class OrderChangeProposalLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the proposal.</summary>
    public Guid ProposalId { get; set; }

    /// <summary>Gets or sets the order line.</summary>
    public Guid PurchaseOrderLineId { get; set; }

    /// <summary>Gets or sets the number of the order line.</summary>
    public int LineNumber { get; set; }

    /// <summary>Gets or sets the description of the order line.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = string.Empty;

    /// <summary>Gets or sets the ordered quantity when the proposal was sent.</summary>
    public decimal OriginalQuantity { get; set; }

    /// <summary>Gets or sets the unit price when the proposal was sent.</summary>
    public decimal OriginalUnitPrice { get; set; }

    /// <summary>Gets or sets the requested delivery date when the proposal was sent.</summary>
    public DateOnly? OriginalDeliveryDate { get; set; }

    /// <summary>Gets or sets the proposed quantity; empty when unchanged.</summary>
    public decimal? ProposedQuantity { get; set; }

    /// <summary>Gets or sets the proposed net unit price; empty when unchanged.</summary>
    public decimal? ProposedUnitPrice { get; set; }

    /// <summary>Gets or sets the proposed delivery date; empty when unchanged.</summary>
    public DateOnly? ProposedDeliveryDate { get; set; }

    /// <summary>Gets or sets the note of the supplier on the line.</summary>
    public string? Note { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
