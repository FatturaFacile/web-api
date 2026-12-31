// <copyright file="PeriodStatusMachine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The life of an accounting period: open, then soft closed, then closed; a closed period returns to open only by an audited reopening.
/// </summary>
public static class PeriodStatusMachine
{
    /// <summary>
    /// Tells whether a period may move from a status to another one.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The next status.</param>
    /// <returns><see langword="true"/> when the transition is allowed.</returns>
    public static bool CanTransition(string from, string to) =>
        (from, to) is (FiscalPeriodStatuses.Open, FiscalPeriodStatuses.SoftClosed)
            or (FiscalPeriodStatuses.SoftClosed, FiscalPeriodStatuses.Closed)
            or (FiscalPeriodStatuses.Closed, FiscalPeriodStatuses.Open);

    /// <summary>
    /// Tells whether a period in a status takes postings.
    /// </summary>
    /// <param name="status">The status of the period.</param>
    /// <param name="privileged">Whether the user may post to a soft closed period.</param>
    /// <returns><see langword="true"/> when the status accepts the posting.</returns>
    public static bool AcceptsPostings(string status, bool privileged) =>
        string.Equals(status, FiscalPeriodStatuses.Open, StringComparison.Ordinal)
        || (privileged && string.Equals(status, FiscalPeriodStatuses.SoftClosed, StringComparison.Ordinal));
}
