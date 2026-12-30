// <copyright file="WorkflowStepStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>State of one approval step.</summary>
public static class WorkflowStepStatuses
{
    /// <summary>Waiting for the assignee.</summary>
    public const string Pending = "pending";

    /// <summary>Approved by the assignee.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected by the assignee.</summary>
    public const string Rejected = "rejected";

    /// <summary>The assignee asked for changes.</summary>
    public const string ChangesRequested = "changes_requested";

    /// <summary>The assignee abstained.</summary>
    public const string Abstained = "abstained";

    /// <summary>No longer needed: the node was already decided.</summary>
    public const string Skipped = "skipped";

    /// <summary>Not decided in time.</summary>
    public const string TimedOut = "timed_out";

    /// <summary>Closed with the instance.</summary>
    public const string Cancelled = "cancelled";
}
