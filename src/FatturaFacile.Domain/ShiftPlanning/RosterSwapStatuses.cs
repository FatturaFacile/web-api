// <copyright file="RosterSwapStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>The two-step approval of a shift swap: the colleague accepts first, then the manager decides.</summary>
public static class RosterSwapStatuses
{
    /// <summary>Waiting for the colleague.</summary>
    public const string PendingPeerAcceptance = "pending_peer_acceptance";

    /// <summary>Waiting for the manager.</summary>
    public const string PendingManagerApproval = "pending_manager_approval";

    /// <summary>The shifts changed hands.</summary>
    public const string Approved = "approved";

    /// <summary>Declined by the colleague or the manager.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [PendingPeerAcceptance, PendingManagerApproval, Approved, Rejected];

    /// <summary>Gets the statuses of a swap that is still open.</summary>
    public static IReadOnlyList<string> Open { get; } = [PendingPeerAcceptance, PendingManagerApproval];
}
