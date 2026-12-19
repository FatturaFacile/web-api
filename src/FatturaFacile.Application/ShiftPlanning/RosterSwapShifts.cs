// <copyright file="RosterSwapShifts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The shifts of a swap request.</summary>
/// <param name="Offered">The shift the requester offers.</param>
/// <param name="Counter">The shift the requester receives in exchange, or null.</param>
public sealed record RosterSwapShifts(RosterShiftAssignment Offered, RosterShiftAssignment? Counter)
{
    /// <summary>Gets the identifiers of the shifts, which are left out of the plan the takers are checked against.</summary>
    public IReadOnlyList<Guid> Ids => Counter is null ? [Offered.Id] : [Offered.Id, Counter.Id];
}
