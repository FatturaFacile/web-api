// <copyright file="DunningEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>One entry of the chronological dunning history of a customer, the Laravel table "dc_events".</summary>
public sealed class DunningEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the event, for example "notice_generated".</summary>
    public string Event { get; set; } = string.Empty;

    /// <summary>Gets or sets the dunning level.</summary>
    public int? Level { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the kind of record the event is about, for example "notice".</summary>
    public string SubjectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the record the event is about.</summary>
    public string SubjectId { get; set; } = string.Empty;

    /// <summary>Gets or sets the details, as JSON.</summary>
    public string? Payload { get; set; }

    /// <summary>Gets or sets the user who caused the event.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets when the event happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
