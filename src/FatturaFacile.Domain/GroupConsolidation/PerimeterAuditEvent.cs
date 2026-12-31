// <copyright file="PerimeterAuditEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>One entry of the audit trail of a perimeter.</summary>
public sealed class PerimeterAuditEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the action code.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the user that acted.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the details of the action, as a JSON object.</summary>
    public string? PayloadJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
