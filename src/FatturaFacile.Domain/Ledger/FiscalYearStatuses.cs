// <copyright file="FiscalYearStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a fiscal year (column "status" of "fiscal_years").
/// </summary>
public static class FiscalYearStatuses
{
    /// <summary>
    /// The year accepts postings.
    /// </summary>
    public const string Open = "open";

    /// <summary>
    /// The year was closed: its result moved to retained earnings.
    /// </summary>
    public const string Closed = "closed";
}
