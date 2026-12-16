// <copyright file="VarianceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Controlling.Margins;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Reads the ledger and the plans by the dimensions of the variance analysis.</summary>
/// <param name="store">The plan store.</param>
/// <param name="actuals">The ledger actuals.</param>
/// <param name="contacts">The contacts, for the country of the customers.</param>
/// <param name="labels">The names of the keys.</param>
public sealed class VarianceReader(BudgetPlanStore store, LedgerActuals actuals, IRepository<Contact> contacts, MarginLabels labels)
{
    private const string Unassigned = "—";

    /// <summary>Gets a plan named in the query string.</summary>
    /// <param name="id">The text of the identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan, or null when none was named.</returns>
    public async Task<ControllingBudgetPlan?> PlanAsync(string? id, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(id) ? null : await store.FindAsync(Guid.Parse(id, CultureInfo.InvariantCulture), cancellationToken).ConfigureAwait(false);

    /// <summary>Totals the postings of some months of a year by dimension.</summary>
    /// <param name="year">The year.</param>
    /// <param name="months">The months.</param>
    /// <param name="group">The dimension.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures by key.</returns>
    public Task<IReadOnlyDictionary<string, VarianceFigureDto>> ActualsAsync(int year, IReadOnlyList<int> months, string group, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(months);
        return ActualsCoreAsync(year, months, group, cancellationToken);
    }

    /// <summary>Totals the lines of a plan over some months by dimension.</summary>
    /// <param name="plan">The plan, or null for no figures.</param>
    /// <param name="months">The months.</param>
    /// <param name="group">The dimension.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures by key.</returns>
    public Task<IReadOnlyDictionary<string, VarianceFigureDto>> PlanFiguresAsync(ControllingBudgetPlan? plan, IReadOnlyList<int> months, string group, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(months);
        return PlanFiguresCoreAsync(plan, months, group, cancellationToken);
    }

    /// <summary>Gets the bridge figures of the lines of a plan; the quantity of a revenue line follows the share of its months.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="months">The months.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<BridgeFiguresDto> PlanBridgeAsync(ControllingBudgetPlan plan, IReadOnlyList<int> months, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(months);
        return PlanBridgeCoreAsync(plan, months, cancellationToken);
    }

    /// <summary>Gets the bridge figures of the postings.</summary>
    /// <param name="year">The year.</param>
    /// <param name="months">The months.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<BridgeFiguresDto> LedgerBridgeAsync(int year, IReadOnlyList<int> months, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(months);
        return LedgerBridgeCoreAsync(year, months, cancellationToken);
    }

    /// <summary>Gives the labels of the keys: the names of the records, or the key spelled out.</summary>
    /// <param name="group">The dimension.</param>
    /// <param name="keys">The keys.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label by key.</returns>
    public Task<IReadOnlyDictionary<string, string>> LabelsAsync(string group, IReadOnlyCollection<string> keys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keys);
        return LabelsCoreAsync(group, keys, cancellationToken);
    }

    private static (string Nature, decimal Amount, decimal Quantity) Bridged(ControllingBudgetLine line, IReadOnlyList<int> months)
    {
        var amount = months.Sum(m => line.GetMonths()[m - 1]);
        var share = line.AnnualTotal == 0m ? months.Count / 12m : amount / line.AnnualTotal;
        return (line.NatureType, amount, line.TargetQuantity * share);
    }

    private static string Spelled(string key) =>
        key.Length == 0
            ? Unassigned
            : string.Join(' ', key.Split('_', StringSplitOptions.RemoveEmptyEntries).Select(w => char.ToUpperInvariant(w[0]) + w[1..]));

    private static string Text(Guid? id) => id?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Key(ControllingLedgerEntry entry, string group, Dictionary<Guid, string> countries) => group switch
    {
        VarianceContract.Nature => entry.NatureType,
        "cost_center" or "department" => Text(entry.CostCenterId),
        "job" => Text(entry.JobId),
        "product_family" => Text(entry.ProductFamilyId),
        "customer" => Text(entry.CustomerId),
        "agent" => Text(entry.SalesAgentId),
        VarianceContract.Geography => entry.CustomerId is { } customer ? countries.GetValueOrDefault(customer, string.Empty) : string.Empty,
        _ => throw new ArgumentOutOfRangeException(nameof(group), group, "Unknown dimension."),
    };

    private static string Key(ControllingBudgetLine line, string group) => group switch
    {
        VarianceContract.Nature => line.NatureType,
        "cost_center" => Text(line.CostCenterId),
        "department" => Text(line.ProductionDepartmentId),
        "job" => Text(line.JobId),
        "product_family" => Text(line.ProductFamilyId),
        "customer" => Text(line.CustomerId),
        "agent" => Text(line.SalesAgentId),
        VarianceContract.Geography => line.CountryCode ?? string.Empty,
        _ => throw new ArgumentOutOfRangeException(nameof(group), group, "Unknown dimension."),
    };

    private async Task<IReadOnlyList<ControllingLedgerEntry>> ReadAsync(int year, IReadOnlyList<int> months, CancellationToken cancellationToken)
    {
        var rows = await actuals.ReadAsync(year, includeAllocations: true, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(e => months.Contains(e.FiscalMonth))];
    }

    private async Task<Dictionary<Guid, string>> CountriesAsync(IReadOnlyList<ControllingLedgerEntry> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Where(e => e.CustomerId is not null).Select(e => e.CustomerId!.Value).Distinct().ToList();
        var found = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(c => c.Id, c => c.Country);
    }

    private async Task<IReadOnlyDictionary<string, VarianceFigureDto>> ActualsCoreAsync(int year, IReadOnlyList<int> months, string group, CancellationToken cancellationToken)
    {
        var rows = await ReadAsync(year, months, cancellationToken).ConfigureAwait(false);
        var countries = string.Equals(group, VarianceContract.Geography, StringComparison.Ordinal)
            ? await CountriesAsync(rows, cancellationToken).ConfigureAwait(false)
            : [];
        return VarianceCalculator.Group(rows.Select(e => (Key(e, group, countries), e.NatureType, e.Amount)));
    }

    private async Task<IReadOnlyDictionary<string, VarianceFigureDto>> PlanFiguresCoreAsync(ControllingBudgetPlan? plan, IReadOnlyList<int> months, string group, CancellationToken cancellationToken)
    {
        if (plan is null || months.Count == 0)
        {
            return new Dictionary<string, VarianceFigureDto>(StringComparer.Ordinal);
        }

        var lines = await store.LinesAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        return VarianceCalculator.Group(lines.Select(l => (Key(l, group), l.NatureType, months.Sum(m => l.GetMonths()[m - 1]))));
    }

    private async Task<BridgeFiguresDto> PlanBridgeCoreAsync(ControllingBudgetPlan plan, IReadOnlyList<int> months, CancellationToken cancellationToken)
    {
        var lines = await store.LinesAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        return VarianceCalculator.Figures([.. lines.Select(l => Bridged(l, months))]);
    }

    private async Task<BridgeFiguresDto> LedgerBridgeCoreAsync(int year, IReadOnlyList<int> months, CancellationToken cancellationToken)
    {
        var rows = await ReadAsync(year, months, cancellationToken).ConfigureAwait(false);
        return VarianceCalculator.Figures([.. rows.Select(e => (e.NatureType, e.Amount, e.Quantity))]);
    }

    private async Task<IReadOnlyDictionary<string, string>> LabelsCoreAsync(string group, IReadOnlyCollection<string> keys, CancellationToken cancellationToken)
    {
        var dimension = string.Equals(group, "department", StringComparison.Ordinal) ? "production_department" : group;
        var names = await labels.ResolveAsync(dimension, keys, cancellationToken).ConfigureAwait(false);
        return keys.ToDictionary(k => k, k => names.GetValueOrDefault(k) ?? Spelled(k), StringComparer.Ordinal);
    }
}
