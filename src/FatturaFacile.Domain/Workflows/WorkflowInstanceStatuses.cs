// <copyright file="WorkflowInstanceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>Lifecycle of a workflow instance.</summary>
public static class WorkflowInstanceStatuses
{
    /// <summary>Waiting for decisions.</summary>
    public const string Pending = "pending";

    /// <summary>Reserved for a started but not yet assigned instance (accepted as a filter only).</summary>
    public const string InProgress = "in_progress";

    /// <summary>Closed with a positive outcome.</summary>
    public const string Approved = "approved";

    /// <summary>Closed with a negative outcome.</summary>
    public const string Rejected = "rejected";

    /// <summary>Cancelled or withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Closed because nobody decided in time.</summary>
    public const string Expired = "expired";

    /// <summary>Gets all values accepted as a filter.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, InProgress, Approved, Rejected, Cancelled, Expired];
}
