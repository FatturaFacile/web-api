// <copyright file="PeriodCloseFindings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// What the journals of a fiscal period say about its closing (the automatic checks of Laravel "PeriodCloseChecklistService"): how
/// many items stand in the way of the closing.
/// </summary>
/// <param name="Drafts">The journals of the period still in draft.</param>
/// <param name="PendingApprovals">The journals of the period waiting for approval.</param>
/// <param name="RecurringDue">The recurring journals due up to the end of the period and not yet posted.</param>
/// <param name="ReversalsDue">The posted journals whose automatic reversal falls in the period and is not yet posted.</param>
/// <param name="UnbalancedEntries">The posted or reversed entries of the period whose lines do not balance.</param>
/// <param name="ControlDifferences">How many of the customer and supplier control accounts differ from their open items at the end of the period.</param>
public sealed record PeriodCloseFindings(int Drafts, int PendingApprovals, int RecurringDue, int ReversalsDue, int UnbalancedEntries, int ControlDifferences)
{
    /// <summary>
    /// Gets the findings of a ledger without journals.
    /// </summary>
    public static PeriodCloseFindings None { get; } = new(0, 0, 0, 0, 0, 0);
}
