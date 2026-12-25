// <copyright file="LeaseRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Reads the lease commitments from the lease schedules.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="versions">The schedule versions.</param>
/// <param name="lines">The schedule lines.</param>
public sealed class LeaseRegister(
    IRepository<LeaseContract> contracts,
    IRepository<LeaseScheduleVersion> versions,
    IRepository<LeaseScheduleLine> lines)
{
    private static readonly string[] AmountColumns = ["within_1y", "between_1y_5y", "beyond_5y", "total_commitment", "closing_liability", "interest_year", "redemption_value"];

    /// <summary>Builds the lease table of a year.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The table.</returns>
    public async Task<JsonObject> TableAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var active = await contracts.ListAsync(c => c.Status != "draft" && c.Status != "cancelled", cancellationToken).ConfigureAwait(false);
        var schedule = await lines.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var numbers = (await versions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(v => v.Id, v => v.VersionNumber);
        var rows = new JsonArray();
        var totals = AmountColumns.ToDictionary(c => c, _ => 0m, StringComparer.Ordinal);
        var dueSixMonths = 0m;
        foreach (var contract in active.OrderBy(c => c.Number, StringComparer.Ordinal))
        {
            // A modification adds a version from a later period on: the newest line of every period applies.
            var current = schedule
                .Where(l => l.LeaseContractId == contract.Id)
                .GroupBy(l => l.PeriodNumber)
                .Select(g => g.OrderByDescending(l => numbers.GetValueOrDefault(l.ScheduleVersionId)).First())
                .OrderBy(l => l.PeriodStart)
                .ToList();
            var amounts = Amounts(contract, current, from, to);
            foreach (var column in AmountColumns)
            {
                totals[column] += amounts[column];
            }

            dueSixMonths += current.Where(l => l.PeriodEnd > to && l.PeriodStart <= to.AddMonths(6)).Sum(l => l.Payment);
            rows.Add(Row(contract, amounts));
        }

        return new JsonObject
        {
            ["source"] = "lease_accounting",
            ["available"] = true,
            ["rows"] = rows,
            ["totals"] = new JsonObject(totals.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)SfMoney.Text(p.Value)))),
            ["due_6m"] = SfMoney.Text(dueSixMonths),
        };
    }

    private static Dictionary<string, decimal> Amounts(LeaseContract contract, List<LeaseScheduleLine> schedule, DateOnly from, DateOnly to)
    {
        var later = schedule.Where(l => l.PeriodEnd > to).ToList();
        var year = schedule.Where(l => l.PeriodEnd >= from && l.PeriodEnd <= to).ToList();
        var within = later.Where(l => l.PeriodStart <= to.AddYears(1)).Sum(l => l.Payment);
        var between = later.Where(l => l.PeriodStart > to.AddYears(1) && l.PeriodStart <= to.AddYears(5)).Sum(l => l.Payment);
        var total = later.Sum(l => l.Payment);
        return new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["within_1y"] = within,
            ["between_1y_5y"] = between,
            ["beyond_5y"] = total - within - between,
            ["total_commitment"] = total,
            ["closing_liability"] = schedule.LastOrDefault(l => l.PeriodEnd <= to)?.ClosingLiability ?? 0m,
            ["interest_year"] = year.Sum(l => l.Interest),
            ["depreciation_year"] = year.Sum(l => l.Depreciation),
            ["redemption_value"] = contract.PurchaseOptionPrice ?? 0m,
        };
    }

    private static JsonObject Row(LeaseContract contract, Dictionary<string, decimal> amounts)
    {
        var row = new JsonObject
        {
            ["number"] = contract.Number,
            ["title"] = contract.Title,
            ["lessor"] = contract.LessorName,
            ["asset_class"] = contract.AssetClass,
        };
        foreach (var (column, amount) in amounts)
        {
            row[column] = SfMoney.Text(amount);
        }

        return row;
    }
}
