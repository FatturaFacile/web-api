// <copyright file="FdrStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Where a flow of the settlement (FdR) stands with the bank.</summary>
public static class FdrStatuses
{
    /// <summary>Imported and not matched with a bank credit yet.</summary>
    public const string Imported = "imported";

    /// <summary>Matched with a bank credit of the right amount, but something in the flow is still to be reviewed.</summary>
    public const string Matched = "matched_iur";

    /// <summary>The figures of the flow, its payments or the bank credit differ.</summary>
    public const string Discrepancy = "discrepancy";

    /// <summary>Closed.</summary>
    public const string Reconciled = "reconciled_ledger";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Imported, Matched, Discrepancy, Reconciled];
}
