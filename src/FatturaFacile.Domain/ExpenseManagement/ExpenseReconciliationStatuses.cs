// <copyright file="ExpenseReconciliationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The reconciliation statuses of a corporate card statement line.</summary>
public static class ExpenseReconciliationStatuses
{
    /// <summary>Not matched to an expense yet.</summary>
    public const string Unmatched = "unmatched";

    /// <summary>Matched to expense lines.</summary>
    public const string Matched = "matched";

    /// <summary>Ignored by finance.</summary>
    public const string Ignored = "ignored";

    /// <summary>Disputed with the issuer.</summary>
    public const string Disputed = "disputed";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Unmatched, Matched, Ignored, Disputed];
}
