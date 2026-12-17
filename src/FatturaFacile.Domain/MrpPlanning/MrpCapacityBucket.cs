// <copyright file="MrpCapacityBucket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>The load of a work center on one day of a run.</summary>
public sealed class MrpCapacityBucket : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly BucketDate { get; set; }

    /// <summary>Gets or sets the available minutes.</summary>
    public int AvailableMinutes { get; set; }

    /// <summary>Gets or sets the loaded minutes.</summary>
    public int LoadedMinutes { get; set; }

    /// <summary>Gets or sets the load in percent.</summary>
    public decimal LoadPercentage { get; set; }

    /// <summary>Gets or sets a value indicating whether the load exceeds the capacity.</summary>
    public bool IsOverloaded { get; set; }

    /// <summary>Gets or sets the proposals loading the day.</summary>
    public IList<Guid> AssignedProposalIds { get; set; } = [];

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
