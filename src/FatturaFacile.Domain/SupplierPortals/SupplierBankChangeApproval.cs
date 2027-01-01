// <copyright file="SupplierBankChangeApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The decision of one user on a bank detail change.</summary>
public sealed class SupplierBankChangeApproval : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the request.</summary>
    public Guid RequestId { get; set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets approved or rejected.</summary>
    public string Decision { get; set; } = string.Empty;

    /// <summary>Gets or sets the comment.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets the time.</summary>
    public DateTime DecidedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
