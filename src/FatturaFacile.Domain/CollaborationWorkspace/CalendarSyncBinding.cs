// <copyright file="CalendarSyncBinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>A calendar of a member bound for synchronisation (table "calendar_sync_bindings").</summary>
public sealed class CalendarSyncBinding : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest calendar identifier or name.</summary>
    public const int CalendarMaxLength = 255;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the calendar provider (<see cref="CalendarProviders"/>).</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the calendar on the provider.</summary>
    public string ExternalCalendarId { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the calendar.</summary>
    public string? ExternalCalendarName { get; set; }

    /// <summary>Gets or sets the direction (<see cref="CalendarSyncDirections"/>).</summary>
    public string SyncDirection { get; set; } = CalendarSyncDirections.BiDirectional;

    /// <summary>Gets or sets a value indicating whether CRM meetings are synchronised.</summary>
    public bool SyncCrmMeetings { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether field service visits are synchronised.</summary>
    public bool SyncFieldServiceVisits { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether approved absences are synchronised.</summary>
    public bool SyncApprovedLeaves { get; set; }

    /// <summary>Gets or sets a value indicating whether tax deadlines are synchronised.</summary>
    public bool SyncTaxDeadlines { get; set; }

    /// <summary>Gets or sets the protected delta token of the provider; never serialised.</summary>
    public string? ProtectedDeltaToken { get; set; }

    /// <summary>Gets or sets the last synchronisation.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>Gets or sets why the last synchronisation failed.</summary>
    public string? LastSyncError { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
