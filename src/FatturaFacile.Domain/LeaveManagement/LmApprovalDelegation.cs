// <copyright file="LmApprovalDelegation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>A delegation: the delegate may decide the approval steps of the delegator between the two days, both included.</summary>
public sealed class LmApprovalDelegation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user who hands over the approvals.</summary>
    public Guid DelegatorUserId { get; set; }

    /// <summary>Gets or sets the substitute.</summary>
    public Guid DelegateUserId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly ValidTo { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets when the delegation was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
