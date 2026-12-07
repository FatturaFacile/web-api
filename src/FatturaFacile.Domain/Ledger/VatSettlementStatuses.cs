// <copyright file="VatSettlementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a VAT settlement: calculated (a proposal that can be calculated again), posted (the settlement entry is in the
/// ledger) and paid.
/// </summary>
public static class VatSettlementStatuses
{
    /// <summary>
    /// The settlement is calculated and not posted yet.
    /// </summary>
    public const string Calculated = "calculated";

    /// <summary>
    /// The settlement entry is posted.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The payable amount was paid.
    /// </summary>
    public const string Paid = "paid";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Calculated, Posted, Paid];
}
