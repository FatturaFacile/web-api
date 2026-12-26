// <copyright file="FinanceKpiWidgetCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>
/// CFO cockpit: DSO, DPO, net working capital, cash runway, aging and VAT liability. Invoices carry no legal entity, so
/// the entity filter narrows the ledger figures only.
/// </summary>
/// <param name="math">The ledger sums.</param>
/// <param name="commerce">The invoices.</param>
/// <param name="treasury">The bank balances and rates.</param>
public sealed class FinanceKpiWidgetCalculator(KpiLedgerMath math, KpiCommerceData commerce, KpiTreasuryData treasury) : IKpiWidgetCalculator
{
    private const int TargetDays = 45;
    private const int TrendMonths = 6;

    private static readonly string[] AssetTypes = [LedgerAccountTypes.Asset];
    private static readonly string[] RevenueTypes = [LedgerAccountTypes.Revenue];
    private static readonly string[] CostTypes = [LedgerAccountTypes.Cogs, LedgerAccountTypes.Expense];
    private static readonly string[] Jurisdictions = ["CH", "IT"];

    /// <inheritdoc/>
    public IReadOnlyList<string> Supports { get; } =
        [KpiCodes.Dso, KpiCodes.Dpo, KpiCodes.NetWorkingCapital, KpiCodes.CashRunway, KpiCodes.ArApAging, KpiCodes.VatLiability];

    /// <summary>The aging bucket of a due date at a day.</summary>
    /// <param name="due">The due date.</param>
    /// <param name="at">The day.</param>
    /// <returns>The bucket.</returns>
    public static string Bucket(DateOnly due, DateOnly at) => (at.DayNumber - due.DayNumber) switch
    {
        <= 0 => "current",
        <= 30 => "1_30",
        <= 60 => "31_60",
        <= 90 => "61_90",
        _ => "over_90",
    };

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

    private static async Task<KpiDataDictionary> DaysPayloadAsync(
        KpiFilter filter,
        Func<KpiFilter, CancellationToken, Task<decimal?>> metric,
        CancellationToken cancellationToken)
    {
        List<KpiDataDictionary> trend = [];
        for (var back = TrendMonths - 1; back >= 0; back--)
        {
            var month = filter.To.AddMonths(-back);
            var start = new DateOnly(month.Year, month.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            end = end > filter.To ? filter.To : end;
            var value = await metric(filter with { From = start, To = end }, cancellationToken).ConfigureAwait(false);
            trend.Add(new KpiDataDictionary { ["period"] = KpiMath.Month(end), ["value"] = value });
        }

        return new KpiDataDictionary { ["unit"] = "days", ["target"] = TargetDays, ["trend"] = trend };
    }

    private async Task<decimal> ReceivablesAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var sales = await commerce.SalesAsync(cancellationToken).ConfigureAwait(false);
        var eliminated = await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false);
        return KpiMath.Round(sales.Where(s => s.Date <= filter.To).Sum(s => s.Open) - eliminated.Balance);
    }

    private async Task<decimal> PayablesAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var purchases = await commerce.PurchasesAsync(cancellationToken).ConfigureAwait(false);
        var eliminated = await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false);
        return KpiMath.Round(purchases.Where(p => p.Date <= filter.To).Sum(p => p.Open) - eliminated.Balance);
    }

    private async Task<decimal?> DsoAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var sales = (await commerce.SalesAsync(cancellationToken).ConfigureAwait(false)).Where(s => s.Date >= filter.From && s.Date <= filter.To).Sum(s => s.Net)
            - (await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false)).Revenue;
        return sales > 0m ? KpiMath.Round(await ReceivablesAsync(filter, cancellationToken).ConfigureAwait(false) / sales * filter.Days) : null;
    }

    private async Task<decimal?> DpoAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var bought = (await commerce.PurchasesAsync(cancellationToken).ConfigureAwait(false)).Where(p => p.Date >= filter.From && p.Date <= filter.To).Sum(p => p.Net)
            - (await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false)).Cogs;
        return bought > 0m ? KpiMath.Round(await PayablesAsync(filter, cancellationToken).ConfigureAwait(false) / bought * filter.Days) : null;
    }

    private async Task<(decimal Receivables, decimal Inventory, decimal Payables, decimal Total)> WorkingCapitalAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var receivables = await ReceivablesAsync(filter, cancellationToken).ConfigureAwait(false);
        var inventory = await math.NetAsync(filter, AssetTypes, from: null, filter.To, cancellationToken, ReportingClasses.Inventory).ConfigureAwait(false);
        var payables = await PayablesAsync(filter, cancellationToken).ConfigureAwait(false);
        return (receivables, inventory, payables, KpiMath.Round(receivables + inventory - payables));
    }

    private async Task<KpiDataDictionary> WorkingCapitalPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var (receivables, inventory, payables, total) = await WorkingCapitalAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["waterfall"] = new[]
            {
                KpiSteps.Step("receivables", context.Money(receivables)),
                KpiSteps.Step("inventory", context.Money(inventory)),
                KpiSteps.Step("payables", context.Money(-payables)),
                KpiSteps.Total("net_working_capital", context.Money(total)),
            },
        };
    }

    private async Task<(decimal Cash, decimal Burn, decimal? Months)> RunwayAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        // Cash at the end of the period (latest balance of each bank account, else the ledger cash accounts) over the average net burn of the last three months; no months means the company is not burning cash.
        var balances = (await treasury.CashBalancesAsync(cancellationToken).ConfigureAwait(false))
            .Where(b => b.Date <= filter.To)
            .GroupBy(b => b.BankAccountId)
            .Select(g => g.OrderByDescending(b => b.Date).First())
            .ToList();
        var fx = await treasury.FxAsync(cancellationToken).ConfigureAwait(false);
        var cash = balances.Count > 0
            ? balances.Sum(b => fx.ToAccounting(b.Currency, b.Balance, b.Date))
            : await math.NetAsync(filter, AssetTypes, from: null, filter.To, cancellationToken, ReportingClasses.Cash).ConfigureAwait(false);
        var window = filter.To.AddMonths(-3).AddDays(1);
        var revenue = await math.NetAsync(filter, RevenueTypes, window, filter.To, cancellationToken, creditNatural: true).ConfigureAwait(false);
        var costs = await math.NetAsync(filter, CostTypes, window, filter.To, cancellationToken).ConfigureAwait(false);
        var burn = KpiMath.Round((costs - revenue) / 3m);
        return (KpiMath.Round(cash), burn, burn > 0m ? KpiMath.Round(cash / burn) : null);
    }

    private async Task<KpiDataDictionary> RunwayPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var (cash, burn, lasting) = await RunwayAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        var months = await math.MonthlyAsync(context.Filter, context.Filter.To.AddMonths(1 - TrendMonths).AddDays(1 - context.Filter.To.Day), context.Filter.To, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "months",
            ["cash"] = context.Money(cash),
            ["monthly_burn"] = context.Money(burn),
            ["self_sustaining"] = lasting is null,
            ["series"] = months
                .Select(m => new KpiDataDictionary { ["period"] = KpiMath.Month(m.Month), ["net_burn"] = context.Money(m.Cogs + m.Expense - m.Revenue) })
                .ToList(),
        };
    }

    private async Task<KpiDataDictionary> AgingPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var to = context.Filter.To;
        var receivables = (await commerce.SalesAsync(cancellationToken).ConfigureAwait(false)).Where(s => s.Date <= to && s.Open != 0m).ToLookup(s => Bucket(s.DueDate, to), s => s.Open, StringComparer.Ordinal);
        var payables = (await commerce.PurchasesAsync(cancellationToken).ConfigureAwait(false)).Where(p => p.Date <= to && p.Open != 0m).ToLookup(p => Bucket(p.DueDate, to), p => p.Open, StringComparer.Ordinal);
        Dictionary<string, decimal> Sums(ILookup<string, decimal> open) => KpiVocabulary.Buckets.ToDictionary(b => b, b => context.Money(open[b].Sum()), StringComparer.Ordinal);
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["buckets"] = KpiVocabulary.Buckets,
            ["receivables"] = Sums(receivables),
            ["payables"] = Sums(payables),
        };
    }

    private async Task<IReadOnlyList<(string Jurisdiction, decimal Output, decimal Input)>> VatAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        // Output VAT of the sales against input VAT of the purchases dated in the period: the invoice jurisdiction for sales, the country of the supplier (CH, otherwise IT) for purchases.
        var sales = (await commerce.SalesAsync(cancellationToken).ConfigureAwait(false)).Where(s => s.Date >= filter.From && s.Date <= filter.To).ToList();
        var purchases = (await commerce.PurchasesAsync(cancellationToken).ConfigureAwait(false)).Where(p => p.Date >= filter.From && p.Date <= filter.To).ToList();
        var suppliers = await commerce.ContactsAsync([.. purchases.Select(p => p.SupplierId).Distinct()], cancellationToken).ConfigureAwait(false);
        string OfSupplier(Guid id) => suppliers.TryGetValue(id, out var contact) && string.Equals(contact.Country, "CH", StringComparison.OrdinalIgnoreCase) ? "CH" : "IT";
        return
        [
            .. Jurisdictions.Select(j => (
                j,
                KpiMath.Round(sales.Where(s => string.Equals(string.Equals(s.Jurisdiction, "CH", StringComparison.Ordinal) ? "CH" : "IT", j, StringComparison.Ordinal)).Sum(s => s.Tax)),
                KpiMath.Round(purchases.Where(p => string.Equals(OfSupplier(p.SupplierId), j, StringComparison.Ordinal)).Sum(p => p.Tax)))),
        ];
    }

    private async Task<KpiDataDictionary> VatPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var rows = await VatAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["jurisdictions"] = rows
                .Select(r => new KpiDataDictionary
                {
                    ["jurisdiction"] = r.Jurisdiction,
                    ["authority"] = string.Equals(r.Jurisdiction, "CH", StringComparison.Ordinal) ? "ESTV/AFC MWST" : "Agenzia delle Entrate LIPE",
                    ["output_vat"] = context.Money(r.Output),
                    ["input_vat"] = context.Money(r.Input),
                    ["liability"] = context.Money(r.Output - r.Input),
                })
                .ToList(),
        };
    }

    private async Task<decimal?> HeadlineAsyncCoreAsync(string code, KpiFilter filter, CancellationToken cancellationToken) => code switch
    {
        KpiCodes.Dso => await DsoAsync(filter, cancellationToken).ConfigureAwait(false),
        KpiCodes.Dpo => await DpoAsync(filter, cancellationToken).ConfigureAwait(false),
        KpiCodes.NetWorkingCapital => (await WorkingCapitalAsync(filter, cancellationToken).ConfigureAwait(false)).Total,
        KpiCodes.CashRunway => (await RunwayAsync(filter, cancellationToken).ConfigureAwait(false)).Months,
        KpiCodes.ArApAging => KpiMath.Round(
            await ReceivablesAsync(filter, cancellationToken).ConfigureAwait(false) - await PayablesAsync(filter, cancellationToken).ConfigureAwait(false)),
        KpiCodes.VatLiability => (await VatAsync(filter, cancellationToken).ConfigureAwait(false)).Sum(v => v.Output - v.Input),
        _ => null,
    };

    private async Task<KpiDataDictionary> PayloadAsyncCoreAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        return code switch
        {
            KpiCodes.Dso => await DaysPayloadAsync(context.Filter, DsoAsync, cancellationToken).ConfigureAwait(false),
            KpiCodes.Dpo => await DaysPayloadAsync(context.Filter, DpoAsync, cancellationToken).ConfigureAwait(false),
            KpiCodes.NetWorkingCapital => await WorkingCapitalPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.CashRunway => await RunwayPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.ArApAging => await AgingPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.VatLiability => await VatPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            _ => [],
        };
    }
}
