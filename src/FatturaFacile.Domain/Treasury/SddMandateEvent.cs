// <copyright file="SddMandateEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>One entry of the append only consent log of a mandate (Laravel "sdd_mandate_events").</summary>
public sealed class SddMandateEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the mandate.</summary>
    public Guid MandateId { get; set; }

    /// <summary>Gets or sets the event type.</summary>
    public string Event { get; set; } = string.Empty;

    /// <summary>Gets or sets the details as JSON.</summary>
    public string? Payload { get; set; }

    /// <summary>Gets or sets who caused the event.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets when it happened (UTC).</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
