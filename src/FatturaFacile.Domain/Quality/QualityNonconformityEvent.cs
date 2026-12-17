// <copyright file="QualityNonconformityEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>One entry of the activity timeline of a non-conformity (table "qms_nonconformity_events").</summary>
public sealed class QualityNonconformityEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the non-conformity.</summary>
    public Guid NonconformityId { get; set; }

    /// <summary>Gets or sets the position in the timeline, from 1.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the event.</summary>
    public string Event { get; set; } = string.Empty;

    /// <summary>Gets or sets the status before.</summary>
    public string? FromStatus { get; set; }

    /// <summary>Gets or sets the status after.</summary>
    public string? ToStatus { get; set; }

    /// <summary>Gets or sets the actor.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the details as JSON (ids, statuses and counts).</summary>
    public string? Payload { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
