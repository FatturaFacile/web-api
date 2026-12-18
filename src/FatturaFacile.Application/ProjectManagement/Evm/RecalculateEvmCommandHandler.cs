// <copyright file="RecalculateEvmCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="RecalculateEvmCommand"/>.</summary>
/// <param name="access">The management rights.</param>
/// <param name="book">The projects.</param>
/// <param name="costing">The project costing.</param>
/// <param name="budgets">The budgets.</param>
/// <param name="versions">The budget versions.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="summaries">The financial summaries.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RecalculateEvmCommandHandler(
    PrjAccess access,
    ProjectBook book,
    ProjectCosting costing,
    IRepository<PrjBudget> budgets,
    IRepository<PrjBudgetVersion> versions,
    IRepository<PrjTask> tasks,
    IRepository<PrjFinancialSummary> summaries,
    IRepository<PrjEvmSnapshot> snapshots,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    IMapper mapper) : IRequestHandler<RecalculateEvmCommand, FinancialSummaryDto>
{
    /// <inheritdoc/>
    public Task<FinancialSummaryDto> Handle(RecalculateEvmCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialSummaryDto> HandleCoreAsync(RecalculateEvmCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        await costing.RollupAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var summary = (await summaries.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))[0];
        summary = (await summaries.GetByIdAsync(summary.Id, cancellationToken).ConfigureAwait(false))!;
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var found = await tasks.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var (actual, planned) = EarnedValue.Ratios(project, found, today);
        var figures = EarnedValue.Compute(await BudgetAtCompletionAsync(project.Id, cancellationToken).ConfigureAwait(false), actual, planned, summary.TotalActualCost);

        project.HealthStatus = figures.Health;
        summary.BudgetAtCompletion = figures.BudgetAtCompletion;
        summary.PlannedValue = figures.PlannedValue;
        summary.EarnedValue = figures.EarnedValue;
        summary.CostPerformanceIndex = EarnedValue.ForSummary(figures.CostPerformanceIndex);
        summary.SchedulePerformanceIndex = EarnedValue.ForSummary(figures.SchedulePerformanceIndex);
        summary.EstimateAtCompletion = figures.EstimateAtCompletion;
        summary.EstimateToComplete = figures.EstimateToComplete;
        summary.VarianceAtCompletion = figures.VarianceAtCompletion;
        summary.LastRecalculatedAt = clock.GetUtcNow().UtcDateTime;
        await KeepSnapshotAsync(project, today, figures, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<FinancialSummaryDto>(summary);
    }

    private async Task<decimal> BudgetAtCompletionAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var found = await budgets.ListAsync(b => b.ProjectId == projectId, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return 0m;
        }

        var budget = found[0];
        if (string.Equals(budget.Status, PrjCostVocabulary.Approved, StringComparison.Ordinal))
        {
            return budget.TotalCostBudget;
        }

        var baseline = (await versions.ListAsync(v => v.BudgetId == budget.Id && v.IsBaseline, cancellationToken).ConfigureAwait(false)).OrderByDescending(v => v.VersionNumber).FirstOrDefault();
        return baseline?.TotalCostBudget ?? 0m;
    }

    private async Task KeepSnapshotAsync(PrjProject project, DateOnly day, EvmFigures figures, CancellationToken cancellationToken)
    {
        var found = await snapshots.ListAsync(s => s.ProjectId == project.Id && s.SnapshotDate == day, cancellationToken).ConfigureAwait(false);
        var snapshot = found.Count > 0 ? found[0] : new PrjEvmSnapshot { ProjectId = project.Id, SnapshotDate = day };
        snapshot.PercentComplete = figures.PercentComplete;
        snapshot.PlannedPercentComplete = figures.PlannedPercentComplete;
        snapshot.BudgetAtCompletion = figures.BudgetAtCompletion;
        snapshot.PlannedValue = figures.PlannedValue;
        snapshot.EarnedValue = figures.EarnedValue;
        snapshot.ActualCost = figures.ActualCost;
        snapshot.CostVariance = figures.CostVariance;
        snapshot.ScheduleVariance = figures.ScheduleVariance;
        snapshot.CostPerformanceIndex = figures.CostPerformanceIndex;
        snapshot.SchedulePerformanceIndex = figures.SchedulePerformanceIndex;
        snapshot.EstimateAtCompletion = figures.EstimateAtCompletion;
        snapshot.EstimateToComplete = figures.EstimateToComplete;
        snapshot.VarianceAtCompletion = figures.VarianceAtCompletion;
        snapshot.HealthStatus = figures.Health;
        snapshot.CalculatedBy = currentUser.UserId;
        if (found.Count > 0)
        {
            snapshots.Update(snapshot);
            return;
        }

        snapshot.AssignCompany(project.CompanyId);
        await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
    }
}
