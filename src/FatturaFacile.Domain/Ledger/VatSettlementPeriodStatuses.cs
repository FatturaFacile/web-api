// <copyright file="VatSettlementPeriodStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a VAT settlement period (table "vat_settlement_periods"): a draft is locked, then filed with the authority.
/// </summary>
public static class VatSettlementPeriodStatuses
{
    /// <summary>
    /// The period was prepared and is still open.
    /// </summary>
    public const string Draft = "DRAFT";

    /// <summary>
    /// The figures of the period are locked.
    /// </summary>
    public const string Locked = "LOCKED";

    /// <summary>
    /// The period was filed with the authority.
    /// </summary>
    public const string Filed = "FILED";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Locked, Filed];
}
