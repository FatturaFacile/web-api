// <copyright file="SupplierActivityLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>One entry of the supplier portal activity log.</summary>
public sealed class SupplierActivityLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the buyer or supplier.</summary>
    public string ActorType { get; set; } = string.Empty;

    /// <summary>Gets or sets the acting user.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the action code.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject type.</summary>
    public string? SubjectType { get; set; }

    /// <summary>Gets or sets the subject.</summary>
    public Guid? SubjectId { get; set; }

    /// <summary>Gets or sets the client address.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the client agent.</summary>
    public string? UserAgent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
