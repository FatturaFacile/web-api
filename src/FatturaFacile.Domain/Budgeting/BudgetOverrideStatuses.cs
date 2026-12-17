// <copyright file="BudgetOverrideStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>Statuses of an override.</summary>
public static class BudgetOverrideStatuses
{
    /// <summary>Waiting for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>Approved and usable.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Used up.</summary>
    public const string Consumed = "consumed";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected, Cancelled, Consumed];
}
