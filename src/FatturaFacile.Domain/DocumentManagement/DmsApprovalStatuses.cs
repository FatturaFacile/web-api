// <copyright file="DmsApprovalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The statuses of a document approval request.</summary>
public static class DmsApprovalStatuses
{
    /// <summary>The request waits for the decision of the current step.</summary>
    public const string Pending = "pending";

    /// <summary>Every step approved the document.</summary>
    public const string Approved = "approved";

    /// <summary>An approver rejected the document.</summary>
    public const string Rejected = "rejected";

    /// <summary>The request was withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected, Cancelled];
}
