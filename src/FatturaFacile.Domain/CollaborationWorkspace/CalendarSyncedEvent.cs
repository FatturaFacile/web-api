// <copyright file="CalendarSyncedEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>Which event of a bound calendar publishes which ERP record.</summary>
public sealed class CalendarSyncedEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The length of the record kind.</summary>
    public const int EntityTypeMaxLength = 40;

    /// <summary>The length of the identifier of the external event.</summary>
    public const int ExternalEventMaxLength = 1024;

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the bound calendar.</summary>
    public Guid BindingId { get; set; }

    /// <summary>Gets or sets the record kind.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the record.</summary>
    public Guid EntityId { get; set; }

    /// <summary>Gets or sets the event in the calendar.</summary>
    public string ExternalEventId { get; set; } = string.Empty;

    /// <summary>Gets or sets the version tag of the event.</summary>
    public string? ExternalEtag { get; set; }

    /// <summary>Gets or sets the fingerprint of what was last published.</summary>
    public string LastSyncedHash { get; set; } = string.Empty;

    /// <summary>Gets or sets when the event ends.</summary>
    public DateTime? EventEndsAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
