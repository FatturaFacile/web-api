// <copyright file="FinancialSnapshots.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Computes the financial snapshot of a project and of every task (WBS node). The budget at completion of the project
/// is spread over the work packages by their estimated hours; the actual and committed cost come from the cost ledger (so
/// they include the allocated overhead and the open purchase orders; cost without a task counts at project level only); the
/// recognized revenue of the project is shared among the nodes in proportion to their budget. A manual bottom-up ETC on a
/// node or on the project replaces the BAC / CPI forecast of that node. The snapshots of the day are replaced on every
/// computation, then the threshold alerts are evaluated.
/// </summary>
/// <param name="sync">The ledger synchronization.</param>
/// <param name="budget">The budget at completion.</param>
/// <param name="rates">The company currency and country.</param>
/// <param name="ledger">The ledger lines.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="overrides">The manual estimates to complete.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="summaries">The financial summaries.</param>
/// <param name="alerts">The threshold alerts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class FinancialSnapshots(
    CostLedgerSync sync,
    BudgetAtCompletionReader budget,
    LedgerRates rates,
    IRepository<PrjCostLedgerEntry> ledger,
    IRepository<PrjTask> tasks,
    IRepository<PrjEtcOverride> overrides,
    IRepository<PrjFinancialSnapshot> snapshots,
    IRepository<PrjFinancialSummary> summaries,
    EvmAlerts alerts,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Computes and stores the snapshots of a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="trigger">What caused the computation.</param>
    /// <param name="asOf">The day; today when none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot of the project.</returns>
    public Task<PrjFinancialSnapshot> ComputeAsync(PrjProject project, string trigger, DateOnly? asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(trigger);
        return ComputeCoreAsync(project, trigger, asOf, cancellationToken);
    }

    private static string Money(decimal value) => FinancialEvm.Round(value).ToString("F4", CultureInfo.InvariantCulture);

    private static decimal Share(decimal part, decimal whole) => whole > 0m ? part / whole : 0m;

    private static (decimal Progress, decimal Planned) ProjectRatios(PrjProject project, IReadOnlyList<PrjTask> found, IReadOnlyList<LedgerNode> nodes, DateOnly date)
    {
        var leaves = nodes.Where(n => n.IsLeaf).ToList();
        if (leaves.Count == 0)
        {
            return EarnedValue.Ratios(project, found, date);
        }

        var bacTotal = leaves.Sum(n => n.Bac);
        return (Share(leaves.Sum(n => n.Ev), bacTotal), Share(leaves.Sum(n => n.Pv), bacTotal));
    }

    private async Task<PrjFinancialSnapshot> ComputeCoreAsync(PrjProject project, string trigger, DateOnly? asOf, CancellationToken cancellationToken)
    {
        var date = asOf ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        await sync.SyncAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var bac = await budget.ReadAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var lines = await ledger.ListAsync(l => l.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var totals = LedgerTotals.Of(lines);
        var found = (await tasks.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderBy(t => t.SortOrder).ToList();
        var nodes = LedgerNodes.Build(found, bac, date, totals);
        var summary = (await summaries.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var recognized = summary?.TotalRecognizedRevenue ?? 0m;
        var manual = await ManualEstimatesAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var kept = (await snapshots.ListAsync(s => s.ProjectId == project.Id && s.SnapshotDate == date, cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.WbsNodeId ?? Guid.Empty)
            .ToDictionary(g => g.Key, g => g.First());

        var (progress, planned) = ProjectRatios(project, found, nodes, date);
        var projectFigures = FinancialEvm.Compute(bac, progress, planned, totals.Actual, manual.TryGetValue(Guid.Empty, out var projectEtc) ? projectEtc : null);
        var reconciliation = await ReconciliationAsync(project, totals, lines, cancellationToken).ConfigureAwait(false);
        var root = await StoreAsync(project, nodeId: null, date, trigger, projectFigures, totals.Committed, recognized, reconciliation, kept, cancellationToken).ConfigureAwait(false);
        var alertNodes = new List<AlertNode> { new(WbsNodeId: null, Label: null, projectFigures.CostPerformanceIndex, projectFigures.SchedulePerformanceIndex, projectFigures.BudgetAbsorptionPercent) };
        foreach (var node in nodes.Where(n => n.Bac > 0m || n.Ac > 0m))
        {
            var figures = FinancialEvm.Compute(node.Bac, Share(node.Ev, node.Bac), Share(node.Pv, node.Bac), node.Ac, manual.TryGetValue(node.Id, out var etc) ? etc : null);
            var revenue = bac > 0m ? recognized * (node.Bac / bac) : 0m;
            _ = await StoreAsync(project, node.Id, date, trigger, figures, node.Committed, revenue, reconciliation: null, kept, cancellationToken).ConfigureAwait(false);
            alertNodes.Add(new AlertNode(node.Id, node.Label, figures.CostPerformanceIndex, figures.SchedulePerformanceIndex, figures.BudgetAbsorptionPercent));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await alerts.EvaluateAsync(project, alertNodes, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return root;
    }

    private async Task<Dictionary<Guid, decimal>> ManualEstimatesAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var rows = await overrides.ListAsync(o => o.ProjectId == projectId, cancellationToken).ConfigureAwait(false);
        var result = new Dictionary<Guid, decimal>();
        foreach (var row in rows.OrderBy(o => o.UpdatedAt ?? o.CreatedAt))
        {
            result[row.WbsNodeId ?? Guid.Empty] = row.EstimateToComplete;
        }

        return result;
    }

    private async Task<string> ReconciliationAsync(PrjProject project, LedgerTotals totals, IReadOnlyList<PrjCostLedgerEntry> lines, CancellationToken cancellationToken)
    {
        var country = await rates.CountryAsync(cancellationToken).ConfigureAwait(false);
        var standard = country switch
        {
            "IT" => "OIC 23",
            "CH" => "Swiss GAAP FER 22",
            _ => null,
        };
        var overhead = lines.Where(l => string.Equals(l.SourceType, PrjLedgerVocabulary.OverheadAllocation, StringComparison.Ordinal)).Sum(l => l.BaseCurrencyActualAmount);
        return JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["standard"] = standard,
            ["valuation_method"] = project.RevenueRecognitionMethod,
            ["managerial_actual_cost"] = Money(totals.Actual),
            ["statutory_cumulative_revenue"] = Money(0m),
            ["statutory_cumulative_cost"] = Money(0m),
            ["cost_difference"] = null,
            ["cost_center_overhead"] = Money(overhead),
            ["last_recognition_date"] = null,
            ["is_reconciled"] = false,
        });
    }

    private async Task<PrjFinancialSnapshot> StoreAsync(
        PrjProject project,
        Guid? nodeId,
        DateOnly date,
        string trigger,
        FinancialFigures figures,
        decimal committed,
        decimal revenue,
        string? reconciliation,
        Dictionary<Guid, PrjFinancialSnapshot> kept,
        CancellationToken cancellationToken)
    {
        var (marginAmount, marginPercent) = FinancialEvm.Margin(revenue, figures.ActualCost);
        var isNew = !kept.TryGetValue(nodeId ?? Guid.Empty, out var snapshot);
        snapshot ??= new PrjFinancialSnapshot { ProjectId = project.Id, WbsNodeId = nodeId, SnapshotDate = date };
        snapshot.CurrencyCode = project.Currency.ToUpperInvariant();
        snapshot.BudgetAtCompletion = figures.BudgetAtCompletion;
        snapshot.PlannedValue = figures.PlannedValue;
        snapshot.EarnedValue = figures.EarnedValue;
        snapshot.ActualCost = figures.ActualCost;
        snapshot.CommittedCost = FinancialEvm.Round(committed);
        snapshot.CostVariance = figures.CostVariance;
        snapshot.ScheduleVariance = figures.ScheduleVariance;
        snapshot.CostPerformanceIndex = figures.CostPerformanceIndex;
        snapshot.SchedulePerformanceIndex = figures.SchedulePerformanceIndex;
        snapshot.EstimateAtCompletion = figures.EstimateAtCompletion;
        snapshot.EstimateToComplete = figures.EstimateToComplete;
        snapshot.VarianceAtCompletion = figures.VarianceAtCompletion;
        snapshot.BudgetAbsorptionPercent = figures.BudgetAbsorptionPercent;
        snapshot.RecognizedRevenue = FinancialEvm.Round(revenue);
        snapshot.GrossMarginAmount = marginAmount;
        snapshot.GrossMarginPercent = marginPercent;
        snapshot.ManualEtcOverride = figures.ManualEtcOverride;
        snapshot.SnapshotTrigger = trigger;
        snapshot.CalculationVersion = FinancialEvm.CalculationVersion;
        snapshot.Reconciliation = reconciliation;
        if (isNew)
        {
            snapshot.AssignCompany(project.CompanyId);
            await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            snapshots.Update(snapshot);
        }

        return snapshot;
    }
}
