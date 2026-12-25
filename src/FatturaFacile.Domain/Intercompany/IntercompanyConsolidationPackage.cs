// <copyright file="IntercompanyConsolidationPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// A stored consolidated financial statement package of a run in one reporting standard. The payload is a snapshot: it is never
/// changed, so the checksum proves later what was handed over.
/// </summary>
public sealed class IntercompanyConsolidationPackage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the reporting standard.</summary>
    public string Standard { get; set; } = string.Empty;

    /// <summary>Gets or sets the package as JSON.</summary>
    public string Payload { get; set; } = "{}";

    /// <summary>Gets or sets the SHA-256 of the payload, in lower case hexadecimal.</summary>
    public string Checksum { get; set; } = string.Empty;

    /// <summary>Gets or sets when the package was generated (UTC).</summary>
    public DateTime GeneratedAt { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
