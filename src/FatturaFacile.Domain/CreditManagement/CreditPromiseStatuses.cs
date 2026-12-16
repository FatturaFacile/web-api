// <copyright file="CreditPromiseStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The statuses of a promise to pay.</summary>
public static class CreditPromiseStatuses
{
    /// <summary>The promise waits for its day.</summary>
    public const string Pending = "pending";

    /// <summary>The customer paid what was promised.</summary>
    public const string Kept = "kept";

    /// <summary>The customer did not pay.</summary>
    public const string Broken = "broken";

    /// <summary>The promise was withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Kept, Broken, Cancelled];

    /// <summary>Gets the outcomes that close a pending promise.</summary>
    public static IReadOnlyList<string> Outcomes { get; } = [Kept, Broken, Cancelled];
}
