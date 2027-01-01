// <copyright file="SupplierProfileChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A change of master data a supplier asked for; nothing changes until a buyer approves it.</summary>
public sealed class SupplierProfileChange : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets or sets the CompanyName value before the request.</summary>
    public string? PreviousCompanyName { get; set; }

    /// <summary>Gets or sets the Email value before the request.</summary>
    public string? PreviousEmail { get; set; }

    /// <summary>Gets or sets the Phone value before the request.</summary>
    public string? PreviousPhone { get; set; }

    /// <summary>Gets or sets the Pec value before the request.</summary>
    public string? PreviousPec { get; set; }

    /// <summary>Gets or sets the SdiCode value before the request.</summary>
    public string? PreviousSdiCode { get; set; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the portal user.</summary>
    public Guid? RequestedByUserId { get; set; }

    /// <summary>Gets or sets the new company name.</summary>
    public string? CompanyName { get; set; }

    /// <summary>Gets or sets the new email.</summary>
    public string? Email { get; set; }

    /// <summary>Gets or sets the new phone.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the new certified email.</summary>
    public string? Pec { get; set; }

    /// <summary>Gets or sets the new SDI code.</summary>
    public string? SdiCode { get; set; }

    /// <summary>Gets or sets the reason of the request.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the pending, approved or rejected.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the decision time.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the deciding user.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the rejection reason.</summary>
    public string? RejectionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
