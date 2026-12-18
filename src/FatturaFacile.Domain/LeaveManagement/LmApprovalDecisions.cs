// <copyright file="LmApprovalDecisions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The decision of an approval step.</summary>
public static class LmApprovalDecisions
{
    /// <summary>Not decided yet.</summary>
    public const string Pending = "pending";

    /// <summary>Approved.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Skipped.</summary>
    public const string Skipped = "skipped";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected, Skipped];
}
