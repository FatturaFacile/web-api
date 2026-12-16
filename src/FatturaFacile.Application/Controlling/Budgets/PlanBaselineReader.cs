// <copyright file="PlanBaselineReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.Controlling.Margins;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Gives the margin reports their budget and rolling forecast baselines, from the active plan of the year of the period.</summary>
/// <param name="plans">The plans.</param>
/// <param name="store">The plan store.</param>
/// <param name="centers">The cost centers.</param>
public sealed class PlanBaselineReader(IRepository<ControllingBudgetPlan> plans, BudgetPlanStore store, IRepository<ControllingCostCenter> centers)
{
    private static readonly string[] Columns =
    [
        "product_family_id",
        "customer_id",
        "country_code",
        "region_code",
        "sales_agent_id",
        "production_department_id",
        "cost_center_id",
        "job_id",
    ];

    /// <summary>Picks the active plan: locked before approved, submitted and draft, then the latest version.</summary>
    /// <param name="candidates">The plans of one year and type.</param>
    /// <returns>The active plan, or null when there is none.</returns>
    public static ControllingBudgetPlan? Active(IEnumerable<ControllingBudgetPlan> candidates) =>
        candidates
            .OrderBy(p => p.Status switch
            {
                BudgetContract.Locked => 0,
                BudgetContract.Approved => 1,
                BudgetContract.Submitted => 2,
                _ => 3,
            })
            .ThenByDescending(p => p.VersionNumber)
            .ThenByDescending(p => p.CreatedAt)
            .FirstOrDefault();

    /// <summary>
    /// Reads the baseline figures by group key; the key of the whole plan is empty. There is none without an active plan, or when the
    /// plans do not hold the grouping column (product and province).
    /// </summary>
    /// <param name="selection">The selection; its comparison mode is a budget mode.</param>
    /// <param name="column">The grouping column, or null for the whole plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures by key.</returns>
    public Task<IReadOnlyDictionary<string, MarginMetricsDto>> ReadAsync(MarginSelection selection, string? column, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return ReadCoreAsync(selection, column, cancellationToken);
    }

    private static bool Holds(string column) => Columns.Contains(column, StringComparer.Ordinal);

    private static string Value(ControllingBudgetLine line, string column) => column switch
    {
        "product_family_id" => Text(line.ProductFamilyId),
        "customer_id" => Text(line.CustomerId),
        "country_code" => line.CountryCode ?? string.Empty,
        "region_code" => line.RegionCode ?? string.Empty,
        "sales_agent_id" => Text(line.SalesAgentId),
        "production_department_id" => Text(line.ProductionDepartmentId),
        "cost_center_id" => Text(line.CostCenterId),
        "job_id" => Text(line.JobId),
        _ => throw new ArgumentOutOfRangeException(nameof(column), column, "Unknown column."),
    };

    private static string Text(Guid? id) => id?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty;

    private static MarginMetricsDto Metrics(IReadOnlyCollection<ControllingBudgetLine> lines, IReadOnlyList<int> months)
    {
        var amounts = lines.Select(l => (l.NatureType, Amount: months.Sum(m => l.GetMonths()[m - 1]))).ToList();
        var revenue = amounts.Where(a => string.Equals(a.NatureType, ControllingContract.RevenueNature, StringComparison.Ordinal)).Sum(a => a.Amount);
        var margin = revenue - amounts.Where(a => !string.Equals(a.NatureType, ControllingContract.RevenueNature, StringComparison.Ordinal)).Sum(a => a.Amount);
        var percent = ControllingMath.Percent(margin, revenue);
        return new MarginMetricsDto
        {
            NetRevenue = revenue,
            GrossMargin = margin,
            GrossMarginPercent = percent,
            CommercialMargin = margin,
            FullIndustrialMargin = margin,
            Margin = margin,
            MarginPercent = percent,
        };
    }

    private async Task<IReadOnlyDictionary<string, MarginMetricsDto>> ReadCoreAsync(MarginSelection selection, string? column, CancellationToken cancellationToken)
    {
        var none = new Dictionary<string, MarginMetricsDto>(StringComparer.OrdinalIgnoreCase);
        if (column is not null && !Holds(column))
        {
            return none;
        }

        var type = string.Equals(selection.CompareMode, MarginContract.RollingForecast, StringComparison.Ordinal)
            ? BudgetContract.RollingForecast
            : BudgetContract.AnnualBudget;
        var year = selection.From.Year;
        var plan = Active(await plans.ListAsync(p => p.FiscalYear == year && p.PlanType == type, cancellationToken).ConfigureAwait(false));
        if (plan is null)
        {
            return none;
        }

        var last = selection.To.Year == year ? selection.To.Month : 12;
        List<int> months = [.. Enumerable.Range(selection.From.Month, Math.Max(0, last - selection.From.Month + 1))];
        IEnumerable<ControllingBudgetLine> lines = await store.LinesAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        foreach (var (name, value) in selection.Filters.Where(f => Holds(f.Key)))
        {
            if (string.Equals(name, "cost_center_id", StringComparison.Ordinal))
            {
                var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                var subtree = MarginFacts.Subtree([.. all], Guid.Parse(value, CultureInfo.InvariantCulture));
                lines = lines.Where(l => subtree.Contains(Text(l.CostCenterId)));
            }
            else
            {
                lines = lines.Where(l => string.Equals(Value(l, name), value, StringComparison.OrdinalIgnoreCase));
            }
        }

        return lines
            .GroupBy(l => column is null ? string.Empty : Value(l, column), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => Metrics([.. g], months), StringComparer.OrdinalIgnoreCase);
    }
}
