// <copyright file="FdrStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Where a flow of the settlement (FdR) stands with the bank.</summary>
public static class FdrStatuses
{
    /// <summary>Imported and not matched with a bank credit yet.</summary>
    public const string Imported = "imported";

    /// <summary>Matched with a bank credit, and the amounts agree.</summary>
    public const string Matched = "matched";

    /// <summary>Matched with a bank credit, and the amounts differ.</summary>
    public const string Discrepancy = "discrepancy";

    /// <summary>Closed.</summary>
    public const string Reconciled = "reconciled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Imported, Matched, Discrepancy, Reconciled];
}
