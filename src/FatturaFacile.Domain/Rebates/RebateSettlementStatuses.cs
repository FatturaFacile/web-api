// <copyright file="RebateSettlementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The statuses of a rebate settlement.
/// </summary>
public static class RebateSettlementStatuses
{
    /// <summary>A proposal being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>A proposal waiting for approval.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>An approved proposal, not executed yet.</summary>
    public const string Approved = "approved";

    /// <summary>Executed: the rebate was credited or claimed.</summary>
    public const string Settled = "settled";

    /// <summary>A withdrawn proposal.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, Approved, Settled, Cancelled];
}
