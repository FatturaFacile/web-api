// <copyright file="CreditCaseStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The statuses of a collection case.</summary>
public static class CreditCaseStatuses
{
    /// <summary>The case is open and no step ran yet.</summary>
    public const string Open = "open";

    /// <summary>A step of the dunning strategy ran.</summary>
    public const string InDunning = "in_dunning";

    /// <summary>The customer promised to pay.</summary>
    public const string Promised = "promised";

    /// <summary>The customer disputes an invoice of the case.</summary>
    public const string Disputed = "disputed";

    /// <summary>The step the case is at escalates it.</summary>
    public const string Escalated = "escalated";

    /// <summary>Nothing is outstanding any more.</summary>
    public const string Resolved = "resolved";

    /// <summary>The debt was given up.</summary>
    public const string WrittenOff = "written_off";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, InDunning, Promised, Disputed, Escalated, Resolved, WrittenOff];

    /// <summary>Gets the statuses of a case that is over.</summary>
    public static IReadOnlyList<string> Closed { get; } = [Resolved, WrittenOff];

    /// <summary>Tells whether a status is one of a closed case.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for a resolved or written off case.</returns>
    public static bool IsClosed(string status) => string.Equals(status, Resolved, StringComparison.Ordinal) || string.Equals(status, WrittenOff, StringComparison.Ordinal);
}
