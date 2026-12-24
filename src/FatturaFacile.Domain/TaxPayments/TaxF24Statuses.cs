// <copyright file="TaxF24Statuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The lifecycle of a tax payment F24 delegation.</summary>
public static class TaxF24Statuses
{
    /// <summary>Being edited.</summary>
    public const string Draft = "draft";

    /// <summary>Every check passed.</summary>
    public const string Validated = "validated";

    /// <summary>Package generated.</summary>
    public const string Exported = "exported";

    /// <summary>Quietanza registered.</summary>
    public const string PaidReconciled = "paid_reconciled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Validated, Exported, PaidReconciled];

    /// <summary>Determines whether a delegation in a status can change.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for draft and validated.</returns>
    public static bool IsEditable(string status) =>
        string.Equals(status, Draft, StringComparison.Ordinal) || string.Equals(status, Validated, StringComparison.Ordinal);
}
