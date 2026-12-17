// <copyright file="MrpScheduleBlock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>The placement of one operation of a planned order on a work center.</summary>
public sealed class MrpScheduleBlock : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the proposal.</summary>
    public Guid ProposalId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the routing work center when an alternative is used.</summary>
    public Guid? OriginalWorkCenterId { get; set; }

    /// <summary>Gets or sets the routing operation sequence.</summary>
    public int OperationSequence { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the loaded minutes.</summary>
    public int Minutes { get; set; }

    /// <summary>Gets or sets the minutes of each day.</summary>
    public IList<MrpSegment> Segments { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether a planner placed the block.</summary>
    public bool IsManual { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
