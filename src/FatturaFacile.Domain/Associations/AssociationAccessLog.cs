// <copyright file="AssociationAccessLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Immutable log of every access verification attempt ("assoc_access_logs").
/// </summary>
public sealed class AssociationAccessLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reader device identifier.</summary>
    public Guid DeviceId { get; set; }

    /// <summary>Gets or sets the access area identifier.</summary>
    public Guid AreaId { get; set; }

    /// <summary>Gets or sets the resolved member identifier, if any.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the resolved credential identifier, if any.</summary>
    public Guid? CredentialId { get; set; }

    /// <summary>Gets or sets the direction ("in" or "out").</summary>
    public string Direction { get; set; } = "in";

    /// <summary>Gets or sets the decision ("allow" or "deny").</summary>
    public string Decision { get; set; } = "deny";

    /// <summary>Gets or sets the machine-readable reason code.</summary>
    public string ReasonCode { get; set; } = string.Empty;

    /// <summary>Gets or sets when the access attempt occurred.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
