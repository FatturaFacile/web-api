// <copyright file="BudgetBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Reads, freezes and describes project budgets.</summary>
/// <param name="budgets">The budgets.</param>
/// <param name="lines">The lines.</param>
/// <param name="versions">The versions.</param>
/// <param name="costing">The job costing.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class BudgetBook(
    IRepository<PrjBudget> budgets,
    IRepository<PrjBudgetLine> lines,
    IRepository<PrjBudgetVersion> versions,
    ProjectCosting costing,
    PrjJournal journal,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IMapper mapper)
{
    /// <summary>Sets the margin of a budget.</summary>
    /// <param name="budget">The budget.</param>
    public static void SetMargin(PrjBudget budget)
    {
        ArgumentNullException.ThrowIfNull(budget);
        budget.ProjectedMarginAmount = budget.TotalRevenueBudget - budget.TotalCostBudget;
        budget.ProjectedMarginPercentage = CostFigures.Percent(budget.ProjectedMarginAmount, budget.TotalRevenueBudget) ?? 0m;
    }

    /// <summary>Gets the budget of a project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget; null when none was saved.</returns>
    public async Task<PrjBudget?> FindAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var found = await budgets.ListAsync(b => b.ProjectId == projectId, cancellationToken).ConfigureAwait(false);

        // Lists are untracked: the budget is read again so that the changes to it are saved.
        return found.Count > 0 ? await budgets.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
    }

    /// <summary>Writes the next version of a budget. The changes are saved by the caller.</summary>
    /// <param name="budget">The budget.</param>
    /// <param name="current">The lines in force.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="baseline">A value indicating whether it is a baseline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddVersionAsync(PrjBudget budget, IReadOnlyList<PrjBudgetLine> current, string reason, bool baseline, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(current);
        return AddVersionCoreAsync(budget, current, reason, baseline, cancellationToken);
    }

    /// <summary>Approves a budget and freezes it as a baseline. The changes are saved by the caller.</summary>
    /// <param name="project">The project.</param>
    /// <param name="budget">The budget.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task FreezeAsync(PrjProject project, PrjBudget budget, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(budget);
        return FreezeCoreAsync(project, budget, reason, cancellationToken);
    }

    /// <summary>Describes a budget with lines and versions.</summary>
    /// <param name="budget">The budget.</param>
    /// <param name="includeReport">A value indicating whether to add the report by category.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<BudgetDto> DescribeAsync(PrjBudget budget, bool includeReport, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(budget);
        return DescribeCoreAsync(budget, includeReport, cancellationToken);
    }

    /// <summary>Reports the budget of a project against its actual cost by category; a project without a budget has a zero budget.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="budget">The budget of the project, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<BudgetReportDto> ReportAsync(Guid projectId, PrjBudget? budget, CancellationToken cancellationToken)
    {
        var actual = await costing.ActualByCategoryAsync(projectId, cancellationToken).ConfigureAwait(false);
        var rows = PrjCostVocabulary.BudgetCategories
            .Select(category => Row(
                category,
                budget is null ? 0m : Planned(budget, category),
                category switch
                {
                    "fleet" => actual["fleet"] + actual["equipment"],
                    "contingency" => 0m,
                    _ => actual[category],
                }))
            .ToList();
        return new BudgetReportDto { Categories = rows, Totals = Row(category: null, rows.Sum(r => r.Budget), rows.Sum(r => r.Actual)) };
    }

    private static decimal Planned(PrjBudget budget, string category) => category switch
    {
        "labour" => budget.LabourBudget,
        "material" => budget.MaterialBudget,
        "supplier" => budget.SupplierBudget,
        "fleet" => budget.FleetBudget,
        "expense" => budget.ExpenseBudget,
        _ => budget.ContingencyBudget,
    };

    private static BudgetReportRowDto Row(string? category, decimal planned, decimal actual) => new()
    {
        Category = category,
        Budget = planned,

        // Purchase orders carry no cost category, so the commitments are reported by the profitability report and not by category.
        Committed = 0m,
        Actual = actual,
        Available = planned - actual,
        ConsumedPercentage = CostFigures.Percent(actual, planned),
    };

    private async Task AddVersionCoreAsync(PrjBudget budget, IReadOnlyList<PrjBudgetLine> current, string reason, bool baseline, CancellationToken cancellationToken)
    {
        var known = await versions.ListAsync(v => v.BudgetId == budget.Id, cancellationToken).ConfigureAwait(false);
        budget.CurrentVersionNumber = known.Count == 0 ? 1 : known.Max(v => v.VersionNumber) + 1;
        var version = new PrjBudgetVersion
        {
            BudgetId = budget.Id,
            VersionNumber = budget.CurrentVersionNumber,
            RevisionReason = reason,
            SnapshotPayload = JsonSerializer.Serialize(new { budget = mapper.Map<BudgetDto>(budget), lines = mapper.Map<List<BudgetLineDto>>(current) }),
            TotalRevenueBudget = budget.TotalRevenueBudget,
            TotalCostBudget = budget.TotalCostBudget,
            IsBaseline = baseline,
            ApprovedBy = currentUser.UserId,
        };
        version.AssignCompany(budget.CompanyId);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
    }

    private async Task FreezeCoreAsync(PrjProject project, PrjBudget budget, string reason, CancellationToken cancellationToken)
    {
        budget.Status = PrjCostVocabulary.Approved;
        budget.ApprovedBy = currentUser.UserId;
        budget.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        var current = await lines.ListAsync(l => l.BudgetId == budget.Id, cancellationToken).ConfigureAwait(false);
        await AddVersionCoreAsync(budget, current, reason, baseline: true, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            project,
            "budget_baselined",
            "Budget frozen as a baseline",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = budget.CurrentVersionNumber, ["total_cost_budget"] = budget.TotalCostBudget },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<BudgetDto> DescribeCoreAsync(PrjBudget budget, bool includeReport, CancellationToken cancellationToken)
    {
        var foundLines = await lines.ListAsync(l => l.BudgetId == budget.Id, cancellationToken).ConfigureAwait(false);
        var foundVersions = await versions.ListAsync(v => v.BudgetId == budget.Id, cancellationToken).ConfigureAwait(false);
        var report = includeReport ? await ReportAsync(budget.ProjectId, budget, cancellationToken).ConfigureAwait(false) : null;

        return mapper.Map<BudgetDto>(budget) with
        {
            Categories = PrjCostVocabulary.BudgetCategories.ToDictionary(c => c, c => Planned(budget, c), StringComparer.Ordinal),
            Lines = mapper.Map<List<BudgetLineDto>>(foundLines.OrderBy(l => l.CreatedAt).ToList()),
            Versions = mapper.Map<List<BudgetVersionDto>>(foundVersions.OrderBy(v => v.VersionNumber).ToList()),
            CategoryReport = report,
        };
    }
}
