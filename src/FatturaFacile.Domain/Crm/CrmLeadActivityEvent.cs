// <copyright file="CrmLeadActivityEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>One thing a lead did.</summary>
public sealed class CrmLeadActivityEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lead.</summary>
    public Guid LeadId { get; set; }

    /// <summary>Gets or sets the type, one of <see cref="CrmLeadEventTypes"/>.</summary>
    public string Type { get; set; } = CrmLeadEventTypes.Custom;

    /// <summary>Gets or sets the instant it happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the details as a JSON object.</summary>
    public string? Metadata { get; set; }

    /// <summary>Gets or sets the identifier of the sender, which makes a repeated delivery recognizable.</summary>
    public string? ExternalId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
