// <copyright file="PeriodCloseCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// An automatic check of the close checklist of a fiscal period.
/// </summary>
/// <param name="Code">The code of the check.</param>
/// <param name="Label">The label.</param>
/// <param name="Blocking">Whether a failed check stops the closing of the period.</param>
/// <param name="Passed">Whether the check passed.</param>
/// <param name="Count">How many items the check found.</param>
public sealed record PeriodCloseCheckDto(string Code, string Label, bool Blocking, bool Passed, int Count)
{
    /// <summary>
    /// Gets a value indicating whether the check stops the closing of the period.
    /// </summary>
    [JsonIgnore]
    public bool StopsClosing => Blocking && !Passed;

    /// <summary>
    /// Builds the checks of a period from what its journals say.
    /// </summary>
    /// <param name="findings">The findings.</param>
    /// <returns>The checks in the order of the checklist.</returns>
    public static IReadOnlyList<PeriodCloseCheckDto> From(PeriodCloseFindings findings)
    {
        ArgumentNullException.ThrowIfNull(findings);
        return
        [
            new("no_drafts", "Draft journals not yet posted", Blocking: true, findings.Drafts == 0, findings.Drafts),
            new("no_pending_approvals", "Journals waiting for approval", Blocking: true, findings.PendingApprovals == 0, findings.PendingApprovals),
            new("recurring_journals_posted", "Recurring journals due and not yet posted", Blocking: true, findings.RecurringDue == 0, findings.RecurringDue),
            new("automatic_reversals_posted", "Automatic reversals due in the period and not yet posted", Blocking: true, findings.ReversalsDue == 0, findings.ReversalsDue),
            new("entries_balanced", "Posted entries whose lines do not balance", Blocking: true, findings.UnbalancedEntries == 0, findings.UnbalancedEntries),
            new("subledgers_reconciled", "Control accounts differing from their open items (customers, suppliers)", Blocking: false, findings.ControlDifferences == 0, findings.ControlDifferences),
        ];
    }
}
