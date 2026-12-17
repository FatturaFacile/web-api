// <copyright file="ScheduleBlockPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>An operation placed on a work center.</summary>
/// <param name="ProposalId">The proposal.</param>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="Sequence">The operation sequence.</param>
/// <param name="Minutes">The minutes.</param>
/// <param name="Segments">The minutes of each day, in date order.</param>
/// <param name="OriginalWorkCenterId">The routing work center when an alternative is used.</param>
public sealed record ScheduleBlockPlan(
    Guid ProposalId,
    Guid WorkCenterId,
    int Sequence,
    int Minutes,
    IReadOnlyList<MrpSegment> Segments,
    Guid? OriginalWorkCenterId)
{
    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate => Segments[0].Date;

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate => Segments[^1].Date;
}
