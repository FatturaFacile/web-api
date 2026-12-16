// <copyright file="ContractsSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The highly probable recurring flows (Laravel "ContractsSource"): the invoicing of the active recurring contracts and the recurring
/// cash items of the treasury (rent, instalments, fees). The scheduled lease payments of the lease accounting are not read: that
/// module is not migrated yet.
/// </summary>
/// <param name="contracts">The recurring contracts.</param>
/// <param name="lines">The lines of the recurring contracts.</param>
/// <param name="cashItems">The recurring cash items of the treasury.</param>
public sealed class ContractsSource(
    IRepository<RecurringContract> contracts,
    IRepository<RecurringContractLine> lines,
    IRepository<RecurringCashItem> cashItems) : IForecastFlowSource
{
    private const int MaxCycles = 400;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return FlowsCoreAsync(context, cancellationToken);
    }

    private static DateOnly Next(RecurringContract contract, DateOnly date) => contract.BillingFrequency switch
    {
        BillingFrequencies.Quarterly => date.AddMonths(3),
        BillingFrequencies.SemiAnnual => date.AddMonths(6),
        BillingFrequencies.Annual => date.AddYears(1),
        BillingFrequencies.CustomDays => date.AddDays(Math.Max(1, contract.CustomIntervalDays ?? 0)),
        _ => date.AddMonths(1),
    };

    private static decimal LineTotal(RecurringContractLine line)
    {
        var subtotal = line.Quantity * line.UnitPrice * (1m - (line.DiscountPercent / 100m));
        return subtotal + (subtotal * (line.TaxRate / 100m));
    }

    private async Task<IReadOnlyList<ForecastFlow>> FlowsCoreAsync(FlowContext context, CancellationToken cancellationToken)
    {
        List<ForecastFlow> flows = [];
        flows.AddRange(await RecurringContractsAsync(context, cancellationToken).ConfigureAwait(false));
        var currency = context.Currency;
        var items = await cashItems.ListAsync(i => i.IsActive && i.Currency == currency, cancellationToken).ConfigureAwait(false);
        foreach (var item in items)
        {
            var inflow = string.Equals(item.Direction, ForecastFlow.Inflow, StringComparison.Ordinal);
            var category = inflow ? "recurring_contract" : "lease";
            flows.AddRange(item.OccurrencesBetween(context.Start, context.End).Select(date =>
                new ForecastFlow(date, inflow ? ForecastFlow.Inflow : ForecastFlow.Outflow, ForecastFlow.Probable, category, item.Name, LiquidityFormat.Round2(item.Amount), "lpApi.category." + category)));
        }

        return flows;
    }

    private async Task<List<ForecastFlow>> RecurringContractsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        var currency = context.Currency;
        var active = await contracts.ListAsync(c => c.Status == RecurringContractStatuses.Active && c.Currency == currency, cancellationToken).ConfigureAwait(false);
        if (active.Count == 0)
        {
            return [];
        }

        var ids = active.Select(c => c.Id).ToList();
        var totals = (await lines.ListAsync(l => ids.Contains(l.RecurringContractId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.RecurringContractId)
            .ToDictionary(g => g.Key, g => g.Sum(LineTotal));
        List<ForecastFlow> flows = [];
        var term = FlowContext.TermDays(terms: null);
        foreach (var contract in active)
        {
            var amount = LiquidityFormat.Round2(totals.GetValueOrDefault(contract.Id));
            if (amount <= 0m)
            {
                continue;
            }

            var date = contract.NextBillingDate;
            var stop = contract.EndDate is { } endDate && endDate < context.End ? endDate : context.End;
            for (var guard = 0; date <= stop && guard < MaxCycles; guard++)
            {
                flows.Add(new ForecastFlow(context.OnOrAfterStart(date.AddDays(term)), ForecastFlow.Inflow, ForecastFlow.Probable, "recurring_contract", contract.ContractNumber, amount, "lpApi.category.recurring_contract"));
                date = Next(contract, date);
            }
        }

        return [.. flows.Where(flow => flow.Date <= context.End)];
    }
}
