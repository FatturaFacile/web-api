// <copyright file="WarrantyClaimStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of a warranty claim (Laravel "WarrantyClaim::Statuses"): open to accepted to resolved, and open to rejected.
/// </summary>
public static class WarrantyClaimStatuses
{
    /// <summary>The claim was raised and waits for a decision.</summary>
    public const string Open = "open";

    /// <summary>An approver accepted the claim.</summary>
    public const string Accepted = "accepted";

    /// <summary>An approver refused the claim.</summary>
    public const string Rejected = "rejected";

    /// <summary>The accepted claim was settled.</summary>
    public const string Resolved = "resolved";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Accepted, Rejected, Resolved];

    /// <summary>
    /// Determines whether a value is a status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
