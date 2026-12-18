// <copyright file="GetProfitabilityWaterfallQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="GetProfitabilityWaterfallQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="ledger">The ledger lines.</param>
public sealed class GetProfitabilityWaterfallQueryHandler(ProjectBook projects, IRepository<PrjFinancialSnapshot> snapshots, IRepository<PrjCostLedgerEntry> ledger)
    : IRequestHandler<GetProfitabilityWaterfallQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetProfitabilityWaterfallQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Step(string key, decimal amount, decimal running, string kind) => new(StringComparer.Ordinal)
    {
        ["key"] = key,
        ["amount"] = SnapshotRows.Amount(amount),
        ["running_total"] = SnapshotRows.Amount(running),
        ["kind"] = kind,
    };

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(GetProfitabilityWaterfallQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var snapshot = (await snapshots.ListAsync(s => s.ProjectId == project.Id && s.WbsNodeId == null, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(s => s.SnapshotDate).FirstOrDefault();
        var bySource = (await ledger.ListAsync(l => l.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.SourceType, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.BaseCurrencyActualAmount), StringComparer.Ordinal);
        var revenue = snapshot?.RecognizedRevenue ?? 0m;
        var running = revenue;
        var cost = 0m;
        var steps = new List<Dictionary<string, object?>> { Step("revenue", revenue, running, "total") };
        foreach (var source in PrjLedgerVocabulary.ActualSources)
        {
            var amount = bySource.GetValueOrDefault(source);
            if (string.Equals(source, PrjLedgerVocabulary.Adjustment, StringComparison.Ordinal) && amount == 0m)
            {
                continue;
            }

            cost += amount;
            running -= amount;
            steps.Add(Step(source, -amount, running, "delta"));
        }

        steps.Add(Step("gross_margin", running, running, "total"));
        var (marginAmount, marginPercent) = FinancialEvm.Margin(revenue, cost);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["project_id"] = project.Id,
            ["currency"] = snapshot?.CurrencyCode ?? project.Currency,
            ["snapshot_date"] = snapshot?.SnapshotDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["recognized_revenue"] = SnapshotRows.Amount(revenue),
            ["total_cost"] = SnapshotRows.Amount(cost),
            ["gross_margin_amount"] = SnapshotRows.Amount(marginAmount),
            ["gross_margin_percent"] = SnapshotRows.Fixed(marginPercent, 2),
            ["steps"] = steps,
            ["variance_bridge"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["budget_at_completion"] = SnapshotRows.Amount(snapshot?.BudgetAtCompletion ?? 0m),
                ["estimate_at_completion"] = SnapshotRows.Amount(snapshot?.EstimateAtCompletion ?? 0m),
                ["variance_at_completion"] = SnapshotRows.Amount(snapshot?.VarianceAtCompletion ?? 0m),
                ["committed_cost"] = SnapshotRows.Amount(snapshot?.CommittedCost ?? 0m),
            },
        };
    }
}
