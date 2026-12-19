// <copyright file="ProjectClosing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>
/// Closing of a project (chiusura commessa) with its checks and its final ledger settlement. At closure the revenue of a project with a
/// recognition method is brought to the invoiced revenue (the residual contract asset is settled against revenue) and the cost still
/// capitalised in work in progress is released to the cost of revenue. The caller owns the transaction.
/// </summary>
/// <param name="entries">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="recognitions">The recognition runs.</param>
/// <param name="summaries">The financial summaries.</param>
/// <param name="history">The status history.</param>
/// <param name="contracts">The billing contracts.</param>
/// <param name="queue">The billing queue.</param>
/// <param name="invoices">The invoices of the projects.</param>
/// <param name="costing">The costs of the projects.</param>
/// <param name="ledger">The ledger poster.</param>
/// <param name="wording">The wording of the checks.</param>
/// <param name="commitments">The open purchase commitments.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class ProjectClosing(
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjRevenueRecognition> recognitions,
    IRepository<PrjFinancialSummary> summaries,
    IRepository<PrjStatusHistory> history,
    BillingBook contracts,
    BillingQueueReader queue,
    ProjectInvoiceReader invoices,
    ProjectCosting costing,
    ProjectLedgerPoster ledger,
    ClosureWording wording,
    ProjectCommitments commitments,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    private static readonly string[] BillingMethods = ["time_and_materials", "time_material", "cost_plus"];

    /// <summary>Lists what prevents the closure (blockers) and what deserves attention (warnings).</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checks.</returns>
    public Task<ClosureChecksDto> ChecksAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return ChecksCoreAsync(project, cancellationToken);
    }

    /// <summary>Closes a project and books its final settlement.</summary>
    /// <param name="project">The project, tracked.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The project is closed or cancelled already.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The checks found blockers.</exception>
    public Task CloseAsync(PrjProject project, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return CloseCoreAsync(project, reason, cancellationToken);
    }

    private static string Text(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private async Task<ClosureChecksDto> ChecksCoreAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var figures = await FiguresAsync(project, cancellationToken).ConfigureAwait(false);
        var blockers = ClosureChecklist.Blockers(figures);
        return new ClosureChecksDto
        {
            CanClose = blockers.Count == 0,
            Blockers = await DescribeAsync(blockers, cancellationToken).ConfigureAwait(false),
            Warnings = await DescribeAsync(ClosureChecklist.Warnings(figures), cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<IReadOnlyList<ClosureIssueDto>> DescribeAsync(IReadOnlyList<ClosureIssue> issues, CancellationToken cancellationToken)
    {
        var described = new List<ClosureIssueDto>(issues.Count);
        foreach (var issue in issues)
        {
            described.Add(new ClosureIssueDto { Code = issue.Code, Message = await wording.DescribeAsync(issue, cancellationToken).ConfigureAwait(false) });
        }

        return described;
    }

    private async Task<ClosureFigures> FiguresAsync(PrjProject project, CancellationToken cancellationToken)
    {
        string[] openStatuses = [PrjTimesheetVocabulary.EntryDraft, PrjTimesheetVocabulary.EntrySubmitted, PrjTimesheetVocabulary.EntryRejected];
        var contract = await contracts.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var open = await entries.CountAsync(e => e.ProjectId == project.Id && openStatuses.Contains(e.Status), cancellationToken).ConfigureAwait(false);
        var pending = await costs.CountAsync(c => c.ProjectId == project.Id && c.ApprovalStatus == PrjCostVocabulary.Pending, cancellationToken).ConfigureAwait(false);
        var bills = contract is not null ? PrjBillingVocabulary.BillsTimeAndMaterials(contract.BillingModel) : BillingMethods.Contains(project.BillingMethod, StringComparer.Ordinal);
        var recognises = project.RevenueRecognitionMethod is not null;
        var unbilledRevenue = 0m;
        if (recognises)
        {
            var last = (await recognitions.ListAsync(r => r.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.AccountingPeriodDate).FirstOrDefault();
            unbilledRevenue = (last?.CumulativeRecognizedRevenue ?? 0m) - await invoices.BilledRevenueAsync(project.Id, cancellationToken).ConfigureAwait(false);
        }

        var unbilled = bills ? await queue.UnbilledValueAsync(project.Id, contract, cancellationToken).ConfigureAwait(false) : 0m;
        var milestones = await queue.UnbilledMilestonesAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var drafts = await invoices.DraftCountAsync(project.Id, cancellationToken).ConfigureAwait(false);

        var openCommitments = await commitments.OpenAsync(project, cancellationToken).ConfigureAwait(false);
        return new ClosureFigures(open, pending, bills, unbilled, milestones, drafts, recognises, CostFigures.Amount(unbilledRevenue), openCommitments);
    }

    private async Task CloseCoreAsync(PrjProject project, string? reason, CancellationToken cancellationToken)
    {
        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw ClosingErrors.AlreadyClosed(project.ProjectNumber, project.Status);
        }

        var checks = await ChecksAsync(project, cancellationToken).ConfigureAwait(false);
        if (!checks.CanClose)
        {
            throw ClosingErrors.Blocked([.. checks.Blockers.Select(b => b.Message)]);
        }

        await costing.RollupAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var summary = (await summaries.GetByIdAsync((await summaries.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))[0].Id, cancellationToken).ConfigureAwait(false))!;
        var billed = await invoices.BilledRevenueAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        decimal? wipRelease = null;
        decimal? settlement = null;
        if (project.RevenueRecognitionMethod is not null)
        {
            var last = (await recognitions.ListAsync(r => r.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.AccountingPeriodDate).FirstOrDefault();
            wipRelease = CostFigures.Amount(summary.TotalActualCost - (last?.CumulativeCostOfRevenue ?? 0m));

            // The contract asset in the ledger is the sum of the run adjustments; reversing it leaves exactly the invoiced revenue in the result.
            settlement = CostFigures.Amount(-(last?.ContractAssetBalance ?? 0m));
            summary.TotalRecognizedRevenue = billed;
            _ = await ledger
                .PostRevenueAsync(
                    new RevenuePosting(ProjectLedgerPoster.ClosureSource, project.Id, today, "Project closure: release WIP and settle contract asset", "PRJ-CLOSE", project.Id, settlement.Value, wipRelease.Value),
                    cancellationToken)
                .ConfigureAwait(false);
        }

        var before = project.Status;
        project.Status = PrjVocabulary.Closed;
        project.ActualEndDate ??= today;
        project.ClosedAt = clock.GetUtcNow().UtcDateTime;
        project.ClosedBy = currentUser.UserId;
        var row = new PrjStatusHistory { ProjectId = project.Id, FromStatus = before, ToStatus = PrjVocabulary.Closed, ChangeReason = reason };
        row.AssignCompany(project.CompanyId);
        await history.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            project,
            "project_closed",
            $"Closed project {project.ProjectNumber}: final cost {Text(summary.TotalActualCost)}, invoiced {Text(billed)}",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = before },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PrjVocabulary.Closed, ["wip_release"] = wipRelease, ["contract_asset_settlement"] = settlement },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
