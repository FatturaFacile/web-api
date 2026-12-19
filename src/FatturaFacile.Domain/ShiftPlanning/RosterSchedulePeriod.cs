// <copyright file="RosterSchedulePeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>A weekly or monthly roster of a location or department.</summary>
public sealed class RosterSchedulePeriod : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the location or department the roster belongs to.</summary>
    public Guid? LocationOrDepartmentId { get; set; }

    /// <summary>Gets or sets the production line the roster belongs to.</summary>
    public Guid? ProductionLineId { get; set; }

    /// <summary>Gets or sets the length of the period (see <see cref="RosterPeriodTypes"/>).</summary>
    public string PeriodType { get; set; } = RosterPeriodTypes.Weekly;

    /// <summary>Gets or sets the labour-law regime (see <see cref="RosterJurisdictions"/>).</summary>
    public string Jurisdiction { get; set; } = RosterJurisdictions.Switzerland;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the status (see <see cref="RosterStatuses"/>).</summary>
    public string Status { get; set; } = RosterStatuses.Draft;

    /// <summary>Gets or sets the moment the roster was published.</summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>Gets or sets the user who published the roster.</summary>
    public Guid? PublishedBy { get; set; }

    /// <summary>Gets or sets the moment the roster was locked.</summary>
    public DateTime? LockedAt { get; set; }

    /// <summary>Gets or sets the user who locked the roster.</summary>
    public Guid? LockedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
