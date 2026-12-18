// <copyright file="ClosureChecklist.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>
/// The checks of the closure of a project (chiusura commessa): it closes only when nothing is left pending (no hours waiting for
/// submission or approval, no pending cost, no billable hours or costs left unbilled on a time and materials contract, no completed
/// milestone left unbilled, no draft invoice left unissued and, for a project that recognises revenue, no recognised revenue left
/// uninvoiced). Open commitments of purchase orders are only a warning.
/// </summary>
public static class ClosureChecklist
{
    /// <summary>Hours still draft, submitted or rejected.</summary>
    public const string OpenTimesheets = "open_timesheets";

    /// <summary>Costs waiting for approval.</summary>
    public const string PendingExpenses = "pending_expenses";

    /// <summary>Hours and costs not invoiced.</summary>
    public const string UnbilledTimeAndMaterials = "unbilled_time_and_materials";

    /// <summary>Completed milestones not invoiced.</summary>
    public const string UnbilledMilestones = "unbilled_milestones";

    /// <summary>Invoices not issued.</summary>
    public const string DraftInvoices = "draft_invoices";

    /// <summary>Recognised revenue not invoiced.</summary>
    public const string UnbilledRecognisedRevenue = "unbilled_recognised_revenue";

    /// <summary>Purchase orders still open.</summary>
    public const string OpenCommitments = "open_commitments";

    /// <summary>Lists what prevents the closure.</summary>
    /// <param name="figures">The figures.</param>
    /// <returns>The blockers.</returns>
    public static IReadOnlyList<ClosureIssue> Blockers(ClosureFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        var blockers = new List<ClosureIssue>();
        if (figures.OpenTimeEntries > 0)
        {
            blockers.Add(new ClosureIssue(OpenTimesheets, figures.OpenTimeEntries, 0m));
        }

        if (figures.PendingCosts > 0)
        {
            blockers.Add(new ClosureIssue(PendingExpenses, figures.PendingCosts, 0m));
        }

        if (figures.BillsTimeAndMaterials && figures.UnbilledValue > 0m)
        {
            blockers.Add(new ClosureIssue(UnbilledTimeAndMaterials, 0, figures.UnbilledValue));
        }

        if (figures.UnbilledMilestones > 0)
        {
            blockers.Add(new ClosureIssue(UnbilledMilestones, figures.UnbilledMilestones, 0m));
        }

        if (figures.DraftInvoices > 0)
        {
            blockers.Add(new ClosureIssue(DraftInvoices, figures.DraftInvoices, 0m));
        }

        if (figures.RecognisesRevenue && figures.UnbilledRecognisedRevenue > 0m)
        {
            blockers.Add(new ClosureIssue(UnbilledRecognisedRevenue, 0, figures.UnbilledRecognisedRevenue));
        }

        return blockers;
    }

    /// <summary>Lists what deserves attention without preventing the closure.</summary>
    /// <param name="figures">The figures.</param>
    /// <returns>The warnings.</returns>
    public static IReadOnlyList<ClosureIssue> Warnings(ClosureFigures figures)
    {
        ArgumentNullException.ThrowIfNull(figures);
        return figures.OpenCommitments > 0m ? [new ClosureIssue(OpenCommitments, 0, figures.OpenCommitments)] : [];
    }
}
