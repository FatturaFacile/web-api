// <copyright file="RosterListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The columns the shift planning lists can be filtered and sorted on.</summary>
public static class RosterListing
{
    /// <summary>Gets the columns of the swap requests.</summary>
    public static GridColumnMap<RosterShiftSwapRequest> Swaps { get; } = new GridColumnMap<RosterShiftSwapRequest>()
        .Add("id", x => x.Id)
        .Add("status", x => x.Status)
        .Add("requester_employee_id", x => x.RequesterEmployeeId)
        .Add("target_peer_employee_id", x => x.TargetPeerEmployeeId)
        .Add("shift_assignment_id", x => x.ShiftAssignmentId)
        .Add("created_at", x => x.CreatedAt);
}
