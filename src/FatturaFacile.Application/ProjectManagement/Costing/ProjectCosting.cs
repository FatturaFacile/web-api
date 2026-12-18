// <copyright file="ProjectCosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Books, approves and rolls up the costs of a project.</summary>
/// <param name="entries">The cost entries.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="summaries">The financial summaries.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="phases">The phases.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ProjectCosting(
    IRepository<PrjCostEntry> entries,
    IRepository<PrjCostAllocation> allocations,
    IRepository<PrjFinancialSummary> summaries,
    IRepository<Invoice> invoices,
    IRepository<PrjTask> tasks,
    IRepository<PrjPhase> phases,
    PrjJournal journal,
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>The ledger source of the work in progress entries.</summary>
    public const string WipSource = "project_cost_entry";

    /// <summary>Books a cost; a source document already booked on the project is returned unchanged.</summary>
    /// <param name="project">The project.</param>
    /// <param name="booking">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<PrjCostEntry> RecordAsync(PrjProject project, CostBooking booking, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(booking);
        return RecordCoreAsync(project, booking, cancellationToken);
    }

    /// <summary>Approves or rejects a pending entry.</summary>
    /// <param name="project">The project.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="reason">The reason of a rejection; null approves.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DecideAsync(PrjProject project, PrjCostEntry entry, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(entry);
        return DecideCoreAsync(project, entry, reason, cancellationToken);
    }

    /// <summary>Gets the approved actual cost by category.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Every category with its cost.</returns>
    public async Task<IReadOnlyDictionary<string, decimal>> ActualByCategoryAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var approved = await entries.ListAsync(e => e.ProjectId == projectId && e.ApprovalStatus == PrjCostVocabulary.Approved, cancellationToken).ConfigureAwait(false);
        return PrjCostVocabulary.CostCategories.ToDictionary(
            category => category,
            category => approved.Where(e => string.Equals(e.CostCategory, category, StringComparison.Ordinal)).Sum(e => e.TotalCost),
            StringComparer.Ordinal);
    }

    /// <summary>Posts the amount an employee is owed for an approved expense: expense account against the reimbursement payable.</summary>
    /// <param name="entry">The approved cost entry of the expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PostReimbursementAsync(PrjCostEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return entry.TotalCost == 0m ? Task.CompletedTask : PostReimbursementCoreAsync(entry, cancellationToken);
    }

    /// <summary>Rebuilds the financial summary from the approved costs. The changes are saved by the caller.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RollupAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return RollupCoreAsync(project, cancellationToken);
    }

    private static string Text(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> State(PrjCostEntry entry) => new(StringComparer.Ordinal)
    {
        ["cost_entry_id"] = entry.Id,
        ["total_cost"] = entry.TotalCost,
        ["approval_status"] = entry.ApprovalStatus,
    };

    private async Task<PrjCostEntry> RecordCoreAsync(PrjProject project, CostBooking booking, CancellationToken cancellationToken)
    {
        var existing = await entries
            .ListAsync(e => e.ProjectId == project.Id && e.CostSourceType == booking.SourceType && e.CostSourceId == booking.SourceId, cancellationToken)
            .ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return existing[0];
        }

        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw CostingErrors.ProjectClosedForCosts(project.ProjectNumber, project.Status);
        }

        await CheckFitsAsync(project.Id, booking, cancellationToken).ConfigureAwait(false);
        var approved = string.Equals(booking.ApprovalStatus, PrjCostVocabulary.Approved, StringComparison.Ordinal);
        var entry = new PrjCostEntry
        {
            ProjectId = project.Id,
            PhaseId = booking.PhaseId,
            TaskId = booking.TaskId,
            CostSourceType = booking.SourceType,
            CostSourceId = booking.SourceId,
            CostCategory = booking.Category,
            Description = booking.Description,
            Quantity = CostFigures.Unit(booking.Quantity),
            Uom = booking.Uom,
            UnitCost = CostFigures.Unit(booking.UnitCost),
            TotalCost = CostFigures.Amount(booking.TotalCost),
            IsBillable = booking.IsBillable,
            IncurredDate = booking.IncurredDate,
            ApprovalStatus = booking.ApprovalStatus,
            ApprovedBy = approved ? currentUser.UserId : null,
            ApprovedAt = approved ? clock.GetUtcNow().UtcDateTime : null,
        };
        entry.AssignCompany(project.CompanyId);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        await AllocateAsync(entry, booking.Allocations, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            project,
            "cost_entry_recorded",
            $"Recorded {entry.CostCategory} cost of {Text(entry.TotalCost)} from {entry.CostSourceType} ({entry.ApprovalStatus})",
            before: null,
            State(entry),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (approved)
        {
            await OnApprovedAsync(project, entry, cancellationToken).ConfigureAwait(false);
        }

        return entry;
    }

    private async Task DecideCoreAsync(PrjProject project, PrjCostEntry entry, string? reason, CancellationToken cancellationToken)
    {
        if (!string.Equals(entry.ApprovalStatus, PrjCostVocabulary.Pending, StringComparison.Ordinal))
        {
            throw CostingErrors.OnlyPending(entry.ApprovalStatus);
        }

        entry.ApprovalStatus = reason is null ? PrjCostVocabulary.Approved : PrjCostVocabulary.Rejected;
        entry.ApprovedBy = currentUser.UserId;
        entry.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        entry.RejectionReason = reason;
        await journal.RecordAsync(
            project,
            "cost_entry_" + entry.ApprovalStatus,
            $"{entry.CostCategory} cost of {Text(entry.TotalCost)} {entry.ApprovalStatus}",
            before: null,
            State(entry),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (reason is not null)
        {
            return;
        }

        await OnApprovedAsync(project, entry, cancellationToken).ConfigureAwait(false);
        if (string.Equals(entry.CostSourceType, PrjCostVocabulary.ExpenseSource, StringComparison.Ordinal))
        {
            await PostReimbursementCoreAsync(entry, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task PostReimbursementCoreAsync(PrjCostEntry entry, CancellationToken cancellationToken)
    {
        var expense = await accounts.ByCodeAsync("5200", "Project Travel & Direct Expenses", "expense", "debit", cancellationToken).ConfigureAwait(false);
        var payable = await accounts.ByCodeAsync("2100", "Employee Expense Reimbursement Payable", "liability", "credit", cancellationToken).ConfigureAwait(false);
        await PostAsync(entry, PrjCostVocabulary.ExpenseSource, "PRJ-EXP", "Project Expense Posting: ", expense, payable, cancellationToken).ConfigureAwait(false);
    }

    private async Task OnApprovedAsync(PrjProject project, PrjCostEntry entry, CancellationToken cancellationToken)
    {
        await RollupCoreAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (project.RevenueRecognitionMethod is null || entry.TotalCost == 0m)
        {
            return;
        }

        var wip = await accounts.ByCodeAsync("1250", "Work in progress on contracts (Lavori in corso su ordinazione)", "asset", "debit", cancellationToken).ConfigureAwait(false);
        var offset = await accounts.ByCodeAsync("5900", "Capitalized WIP cost offset (Variazione lavori in corso)", "expense", "credit", cancellationToken).ConfigureAwait(false);
        await PostAsync(entry, WipSource, "PRJ-COST", "Project Cost Posting: ", wip, offset, cancellationToken).ConfigureAwait(false);
    }

    private async Task PostAsync(PrjCostEntry entry, string source, string prefix, string label, Guid debit, Guid credit, CancellationToken cancellationToken)
    {
        var text = label + entry.CostCategory;
        _ = await poster.PostAsync(
            new SourcePosting(
                source,
                entry.Id,
                entry.IncurredDate,
                text,
                [
                    new() { AccountId = debit, DebitAmount = entry.TotalCost, Description = text, ProjectId = entry.ProjectId },
                    new() { AccountId = credit, CreditAmount = entry.TotalCost, Description = text, ProjectId = entry.ProjectId },
                ],
                EntryNumber: SourcePosting.NewEntryNumber(prefix)),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task RollupCoreAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var found = await summaries.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var summary = found.Count > 0 ? await summaries.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
        if (summary is null)
        {
            summary = new PrjFinancialSummary { ProjectId = project.Id };
            summary.AssignCompany(project.CompanyId);
            await summaries.AddAsync(summary, cancellationToken).ConfigureAwait(false);
        }

        var actual = await ActualByCategoryAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var total = actual.Values.Sum();
        var billed = await invoices.ListAsync(i => i.ProjectId == project.Id && i.Status == InvoiceStatuses.Posted, cancellationToken).ConfigureAwait(false);
        summary.TotalContractRevenue = project.ContractValue;
        summary.TotalInvoicedRevenue = CostFigures.Amount(billed.Sum(i => i.IsCreditNote ? -i.TotalNet : i.TotalNet));
        summary.ActualMaterialCost = actual["material"];
        summary.ActualLabourCost = actual["labour"];
        summary.ActualSupplierCost = actual["supplier"];
        summary.ActualFleetCost = actual["fleet"] + actual["equipment"];
        summary.ActualExpenseCost = actual["expense"];
        summary.TotalActualCost = total;
        summary.GrossProfitAmount = project.ContractValue - total;
        summary.GrossProfitPercentage = CostFigures.Percent(project.ContractValue - total, project.ContractValue) ?? 0m;
        summary.LastRecalculatedAt = clock.GetUtcNow().UtcDateTime;
    }

    private async Task CheckFitsAsync(Guid projectId, CostBooking booking, CancellationToken cancellationToken)
    {
        if (booking.TaskId is { } task && !await tasks.AnyAsync(t => t.Id == task && t.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw CostingErrors.TaskNotInProject("task_id");
        }

        if (booking.PhaseId is { } phase && !await phases.AnyAsync(p => p.Id == phase && p.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw PrjErrors.PhaseNotInProject();
        }

        if (booking.Allocations.Count == 0)
        {
            return;
        }

        var ids = booking.Allocations.Select(a => a.TaskId).Distinct().ToList();
        var known = await tasks.CountAsync(t => t.ProjectId == projectId && ids.Contains(t.Id), cancellationToken).ConfigureAwait(false);
        if (known != ids.Count)
        {
            throw CostingErrors.AllocationNeedsTask();
        }

        if (booking.Allocations.Sum(a => a.Percentage) != 100m)
        {
            throw CostingErrors.AllocationNotWhole();
        }
    }

    /// <summary>Splits the cost; the last share takes the rounding residual so the shares add up.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="shares">The task shares.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    private async Task AllocateAsync(PrjCostEntry entry, IReadOnlyList<(Guid TaskId, decimal Percentage)> shares, CancellationToken cancellationToken)
    {
        var remaining = entry.TotalCost;
        for (var index = 0; index < shares.Count; index++)
        {
            var (task, percentage) = shares[index];
            var amount = index == shares.Count - 1 ? remaining : CostFigures.Amount(entry.TotalCost * percentage / 100m);
            remaining -= amount;
            var share = new PrjCostAllocation { CostEntryId = entry.Id, TaskId = task, AllocationPercentage = CostFigures.Amount(percentage), AllocatedAmount = amount };
            share.AssignCompany(entry.CompanyId);
            await allocations.AddAsync(share, cancellationToken).ConfigureAwait(false);
        }
    }
}
