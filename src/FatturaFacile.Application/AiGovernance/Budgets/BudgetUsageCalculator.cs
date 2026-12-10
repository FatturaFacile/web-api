// <copyright file="BudgetUsageCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Adds up the consumption ledger of a billing period against the budgets (Laravel "TokenConsumptionBudgetService::usage"): the
/// rows of the period are read once and every budget counts the rows its scope covers.
/// </summary>
/// <param name="ledger">The consumption ledger.</param>
/// <param name="executor">The query executor.</param>
public sealed class BudgetUsageCalculator(IRepository<AiTokenLedger> ledger, IQueryExecutor executor)
{
    private const int CostDecimals = 4;
    private const int PercentDecimals = 2;

    /// <summary>Computes the consumption of one budget.</summary>
    /// <param name="budget">The budget.</param>
    /// <param name="rows">The ledger rows of the billing period.</param>
    /// <returns>The consumption and its state.</returns>
    public static BudgetUsageDto Usage(AiTokenBudget budget, IReadOnlyList<LedgerUsageRow> rows)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(rows);
        var covered = rows.Where(row => Covers(budget, row)).ToList();
        var tokens = covered.Sum(r => r.TotalTokens);
        var cost = covered.Sum(r => AiGovernanceDefaults.Convert(r.EstimatedCost, r.Currency, budget.Currency));
        var tokenPercent = budget.MonthlyTokenLimit switch
        {
            null => (decimal?)null,
            0 => 100m,
            { } limit => (decimal)tokens / limit * 100m,
        };
        var costPercent = budget.MonthlyCostLimit switch
        {
            null => (decimal?)null,
            { } limit when limit <= 0m => 100m,
            { } limit => cost / limit * 100m,
        };
        var percent = Math.Max(tokenPercent ?? 0m, costPercent ?? 0m);
        return new BudgetUsageDto(
            tokens,
            Math.Round(cost, CostDecimals, MidpointRounding.AwayFromZero),
            Round(tokenPercent),
            Round(costPercent),
            Math.Round(percent, PercentDecimals, MidpointRounding.AwayFromZero),
            StateOf(percent, budget.AlertThresholdPercent));
    }

    /// <summary>Reads the ledger rows of a billing period.</summary>
    /// <param name="period">The billing period, "YYYY-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<LedgerUsageRow>> LoadAsync(string period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return executor.ToListAsync(
            ledger.Query()
                .Where(l => l.BillingPeriod == period)
                .Select(l => new LedgerUsageRow(l.UserId, l.DepartmentId, l.FeatureCode, l.ModelName, l.Currency, l.InputTokens, l.OutputTokens, l.TotalTokens, l.EstimatedCost)),
            cancellationToken);
    }

    /// <summary>Presents budgets with their consumption of a billing period.</summary>
    /// <param name="list">The budgets.</param>
    /// <param name="period">The billing period, "YYYY-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budgets, in the order given.</returns>
    public Task<IReadOnlyList<BudgetDto>> PresentAsync(IReadOnlyList<AiTokenBudget> list, string period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        return PresentCoreAsync(list, period, cancellationToken);
    }

    private static bool Covers(AiTokenBudget budget, LedgerUsageRow row)
    {
        var sameUser = budget.UserId is null || row.UserId == budget.UserId;
        var sameDepartment = budget.DepartmentId is null || row.DepartmentId == budget.DepartmentId;
        var sameFeature = string.Equals(budget.FeatureCode, FeatureCodes.All, StringComparison.Ordinal) || string.Equals(row.FeatureCode, budget.FeatureCode, StringComparison.Ordinal);
        return sameUser && sameDepartment && sameFeature;
    }

    private static string StateOf(decimal percent, int threshold) => percent switch
    {
        >= 100m => "exceeded",
        _ when percent >= threshold => "warning",
        _ => "ok",
    };

    private static decimal? Round(decimal? percent) => percent is { } value ? Math.Round(value, PercentDecimals, MidpointRounding.AwayFromZero) : null;

    private async Task<IReadOnlyList<BudgetDto>> PresentCoreAsync(IReadOnlyList<AiTokenBudget> list, string period, CancellationToken cancellationToken)
    {
        var rows = await LoadAsync(period, cancellationToken).ConfigureAwait(false);
        return [.. list.Select(budget => BudgetDto.From(budget, Usage(budget, rows)))];
    }
}
