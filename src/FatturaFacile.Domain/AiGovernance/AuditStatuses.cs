// <copyright file="AuditStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The outcome of an execution recorded in the AI transparency register (Laravel "AuditStatus").
/// </summary>
public static class AuditStatuses
{
    /// <summary>The call finished.</summary>
    public const string Completed = "completed";

    /// <summary>A hard capped budget stopped the call.</summary>
    public const string BlockedBudget = "blocked_budget";

    /// <summary>A person objected to the AI processing.</summary>
    public const string BlockedOptOut = "blocked_opt_out";

    /// <summary>No route satisfied the sovereignty rules.</summary>
    public const string BlockedSovereigntyPolicy = "blocked_sovereignty_policy";

    /// <summary>The result waits for a human decision.</summary>
    public const string PendingHitlApproval = "pending_hitl_approval";

    /// <summary>A reviewer approved the result.</summary>
    public const string HitlApproved = "hitl_approved";

    /// <summary>A reviewer rejected the result.</summary>
    public const string HitlRejected = "hitl_rejected";

    /// <summary>The call failed.</summary>
    public const string Error = "error";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 32;

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Completed, BlockedBudget, BlockedOptOut, BlockedSovereigntyPolicy, PendingHitlApproval, HitlApproved, HitlRejected, Error];

    /// <summary>Gets the statuses whose result must not be used.</summary>
    public static IReadOnlyList<string> BlockedOrFailed { get; } = [BlockedBudget, BlockedOptOut, BlockedSovereigntyPolicy, HitlRejected, Error];

    /// <summary>Determines whether a status is a block or a failure, so that the result must not be used.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for a blocked, rejected or failed execution.</returns>
    public static bool IsBlockedOrFailed(string? status) => status is not null && BlockedOrFailed.Contains(status, StringComparer.Ordinal);
}
