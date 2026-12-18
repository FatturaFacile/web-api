// <copyright file="LmApprovalChain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The approval chain of a leave type, optionally of one country: one to three ordered steps.</summary>
public sealed class LmApprovalChain : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the leave type code.</summary>
    public string LeaveType { get; set; } = string.Empty;

    /// <summary>Gets or sets the country (CH or IT), or null for every country.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets a value indicating whether the chain applies to new requests.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
