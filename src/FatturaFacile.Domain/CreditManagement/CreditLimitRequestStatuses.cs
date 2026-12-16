// <copyright file="CreditLimitRequestStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The statuses of a credit limit request.</summary>
public static class CreditLimitRequestStatuses
{
    /// <summary>The request waits for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>The request was approved and the limit applied.</summary>
    public const string Approved = "approved";

    /// <summary>The request was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>The request was withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected, Cancelled];
}
