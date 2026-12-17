// <copyright file="ManufacturingEdgeGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>An edge gateway that relays machine telemetry, authenticated by a shared HMAC secret.</summary>
public sealed class ManufacturingEdgeGateway : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected shared secret.</summary>
    public string SecretProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the gateway may send data.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the last time the gateway sent data.</summary>
    public DateTime? LastSeenAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
