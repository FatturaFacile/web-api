// <copyright file="WithholdingSettlementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a withholding settlement (table "withholding_settlements"): calculated, then paid.
/// </summary>
public static class WithholdingSettlementStatuses
{
    /// <summary>
    /// The settlement was calculated and is waiting for the F24 payment.
    /// </summary>
    public const string Calculated = "calculated";

    /// <summary>
    /// The settlement was paid.
    /// </summary>
    public const string Paid = "paid";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Calculated, Paid];
}
