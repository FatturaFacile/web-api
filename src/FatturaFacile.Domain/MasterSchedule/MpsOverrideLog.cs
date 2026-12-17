// <copyright file="MpsOverrideLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterSchedule;

/// <summary>The audit trail of a manual edit; the author is the creator of the row.</summary>
public sealed class MpsOverrideLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the bucket.</summary>
    public Guid BucketId { get; set; }

    /// <summary>Gets or sets the item schedule.</summary>
    public Guid ScheduleId { get; set; }

    /// <summary>Gets or sets the edited field.</summary>
    public string Field { get; set; } = string.Empty;

    /// <summary>Gets or sets the value before.</summary>
    public decimal? OldValue { get; set; }

    /// <summary>Gets or sets the value after.</summary>
    public decimal? NewValue { get; set; }

    /// <summary>Gets or sets the zone at the time of the edit.</summary>
    public string TimeFenceZone { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether a management override was used.</summary>
    public bool ManagementOverride { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
