// <copyright file="ExecutiveKpiWidgetCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>CEO cockpit: revenue against budget, EBITDA, net financial position, order backlog and headcount.</summary>
/// <param name="math">The ledger sums.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="people">The employees.</param>
public sealed class ExecutiveKpiWidgetCalculator(KpiLedgerMath math, KpiLedgerData ledger, KpiOrderData orders, KpiPeopleData people) : IKpiWidgetCalculator
{
    private static readonly string[] ClosedOrderStatuses =
        [SalesOrderStatus.Draft, SalesOrderStatus.Cancelled, SalesOrderStatus.Rejected, SalesOrderStatus.Completed, "closed"];

    private static readonly string[] RevenueTypes = [LedgerAccountTypes.Revenue];
    private static readonly string[] CogsTypes = [LedgerAccountTypes.Cogs];
    private static readonly string[] ExpenseTypes = [LedgerAccountTypes.Expense];
    private static readonly string[] AssetTypes = [LedgerAccountTypes.Asset];
    private static readonly string[] LiabilityTypes = [LedgerAccountTypes.Liability];

    /// <inheritdoc/>
    public IReadOnlyList<string> Supports { get; } =
        [KpiCodes.RevenueYtdVsBudget, KpiCodes.Ebitda, KpiCodes.NetFinancialPosition, KpiCodes.OrderBacklog, KpiCodes.HeadcountFte];

    /// <summary>Tells whether an order still carries an obligation.</summary>
    /// <param name="status">The order status.</param>
    /// <returns><see langword="true"/> when open.</returns>
    public static bool IsOpenOrder(string status) => !ClosedOrderStatuses.Contains(status, StringComparer.Ordinal);

    /// <inheritdoc/>
    public Task<decimal?> HeadlineAsync(string code, KpiFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return HeadlineAsyncCoreAsync(code, filter, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiDataDictionary> PayloadAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return PayloadAsyncCoreAsync(code, context, cancellationToken);
    }

    private async Task<KpiDataDictionary> HeadcountPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var employed = await EmployedAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "fte",
            ["breakdown"] = new KpiDataDictionary
            {
                ["headcount"] = employed.Count,
                ["by_company"] = employed
                    .GroupBy(p => p.CompanyId)
                    .Select(g => new KpiDataDictionary { ["company_id"] = g.Key, ["fte"] = KpiMath.Round(g.Sum(p => p.FteRatio)) })
                    .ToList(),
            },
        };
    }

    private async Task<decimal> RevenueAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var revenue = await math.NetAsync(filter, RevenueTypes, filter.From, filter.To, cancellationToken, creditNatural: true).ConfigureAwait(false);
        var eliminated = await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false);
        return KpiMath.Round(revenue - eliminated.Revenue);
    }

    private async Task<(decimal Revenue, decimal Cogs, decimal Opex, decimal Ebitda, decimal? Margin)> EbitdaAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var revenue = await RevenueAsync(filter, cancellationToken).ConfigureAwait(false);
        var eliminated = await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false);
        var cogs = await math.NetAsync(filter, CogsTypes, filter.From, filter.To, cancellationToken).ConfigureAwait(false) - eliminated.Cogs;

        // Depreciation and other non-cash expenses sit below EBITDA.
        var expenses = await math.NetAsync(filter, ExpenseTypes, filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var nonCash = await math.NetAsync(filter, ExpenseTypes, filter.From, filter.To, cancellationToken, ReportingClasses.NonCashExpense).ConfigureAwait(false);
        var opex = expenses - nonCash - eliminated.Opex;
        var ebitda = KpiMath.Round(revenue - cogs - opex);
        return (revenue, KpiMath.Round(cogs), KpiMath.Round(opex), ebitda, KpiMath.Percent(ebitda, revenue));
    }

    private async Task<KpiDataDictionary> EbitdaPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var (revenue, cogs, opex, ebitda, margin) = await EbitdaAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["margin_percent"] = margin,
            ["waterfall"] = new[]
            {
                KpiSteps.Step("revenue", context.Money(revenue)),
                KpiSteps.Step("cogs", context.Money(-cogs)),
                KpiSteps.Step("opex", context.Money(-opex)),
                KpiSteps.Total("ebitda", context.Money(ebitda)),
            },
        };
    }

    private async Task<KpiDataDictionary> RevenuePayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var filter = context.Filter;
        var months = await math.MonthlyAsync(filter, filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var budget = (await ledger.RevenueBudgetAsync(cancellationToken).ConfigureAwait(false))
            .Where(b => (filter.CompanyIds.Count == 0 || filter.IncludesCompany(b.CompanyId)) && filter.IncludesCostCenter(b.CostCenterId))
            .ToLookup(b => b.Month);
        var total = months.Sum(m => budget[m.Month].Sum(b => b.Amount));
        var variance = await RevenueAsync(filter, cancellationToken).ConfigureAwait(false) - total;
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["series"] = months
                .Select(m => new KpiDataDictionary
                {
                    ["period"] = KpiMath.Month(m.Month),
                    ["actual"] = context.Money(m.Revenue),
                    ["budget"] = context.Money(budget[m.Month].Sum(b => b.Amount)),
                })
                .ToList(),
            ["budget_value"] = context.Money(total),
            ["variance"] = context.Money(variance),
            ["variance_percent"] = KpiMath.Percent(variance, total),
        };
    }

    private Task<decimal> CashAsync(KpiFilter filter, CancellationToken cancellationToken) =>
        math.NetAsync(filter, AssetTypes, from: null, filter.To, cancellationToken, ReportingClasses.Cash);

    private Task<decimal> DebtAsync(KpiFilter filter, CancellationToken cancellationToken) =>
        math.NetAsync(filter, LiabilityTypes, from: null, filter.To, cancellationToken, ReportingClasses.NonCurrentLiability, creditNatural: true);

    private async Task<List<KpiOrder>> BacklogAsync(KpiFilter filter, CancellationToken cancellationToken) =>
        [.. (await orders.OrdersAsync(cancellationToken).ConfigureAwait(false)).Where(o => IsOpenOrder(o.Status) && o.Date <= filter.To && o.OpenValue > 0m)];

    private async Task<List<KpiPerson>> EmployedAsync(KpiFilter filter, CancellationToken cancellationToken) =>
    [
        .. (await people.PeopleAsync(cancellationToken).ConfigureAwait(false))
            .Where(p => p.EmployedOn(filter.To) && filter.IncludesCompany(p.CompanyId) && filter.IncludesCostCenter(p.CostCenterId)),
    ];

    private async Task<decimal?> HeadlineAsyncCoreAsync(string code, KpiFilter filter, CancellationToken cancellationToken) => code switch
    {
        KpiCodes.RevenueYtdVsBudget => await RevenueAsync(filter, cancellationToken).ConfigureAwait(false),
        KpiCodes.Ebitda => (await EbitdaAsync(filter, cancellationToken).ConfigureAwait(false)).Ebitda,
        KpiCodes.NetFinancialPosition => KpiMath.Round(
            await CashAsync(filter, cancellationToken).ConfigureAwait(false) - await DebtAsync(filter, cancellationToken).ConfigureAwait(false)),
        KpiCodes.OrderBacklog => KpiMath.Round((await BacklogAsync(filter, cancellationToken).ConfigureAwait(false)).Sum(o => o.OpenValue)),
        KpiCodes.HeadcountFte => KpiMath.Round((await EmployedAsync(filter, cancellationToken).ConfigureAwait(false)).Sum(p => p.FteRatio)),
        _ => null,
    };

    private async Task<KpiDataDictionary> PayloadAsyncCoreAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        return code switch
        {
            KpiCodes.RevenueYtdVsBudget => await RevenuePayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.Ebitda => await EbitdaPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.NetFinancialPosition => new()
            {
                ["unit"] = "currency",
                ["breakdown"] = new KpiDataDictionary
                {
                    ["liquidity"] = context.Money(await CashAsync(context.Filter, cancellationToken).ConfigureAwait(false)),
                    ["financial_debt"] = context.Money(await DebtAsync(context.Filter, cancellationToken).ConfigureAwait(false)),
                },
            },
            KpiCodes.OrderBacklog => new()
            {
                ["unit"] = "currency",
                ["series"] = (await BacklogAsync(context.Filter, cancellationToken).ConfigureAwait(false))
                    .GroupBy(o => KpiMath.Month(o.Date), StringComparer.Ordinal)
                    .OrderBy(g => g.Key, StringComparer.Ordinal)
                    .Select(g => new KpiDataDictionary { ["period"] = g.Key, ["value"] = context.Money(g.Sum(o => o.OpenValue)) })
                    .ToList(),
            },
            KpiCodes.HeadcountFte => await HeadcountPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            _ => [],
        };
    }
}
