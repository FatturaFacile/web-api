// <copyright file="DailyTimeRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The working time of a user on one day, entered by hand.</summary>
public sealed class DailyTimeRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the local day.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the worked minutes.</summary>
    public int WorkedMinutes { get; set; }

    /// <summary>Gets or sets the start, in UTC.</summary>
    public DateTime? StartTime { get; set; }

    /// <summary>Gets or sets the end, in UTC.</summary>
    public DateTime? EndTime { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the break minutes.</summary>
    public int? BreakMinutes { get; set; }

    /// <summary>Gets or sets the minutes of the longest break that counts towards the legal minimum.</summary>
    public int? QualifyingBreakMinutes { get; set; }

    /// <summary>Gets or sets the work location, one of <see cref="WorkLocations"/>.</summary>
    public string? WorkLocation { get; set; }

    /// <summary>Gets or sets the note on the work location.</summary>
    public string? WorkLocationNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
