// <copyright file="CashFlowBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Builds the cash flow statement (OIC 10 or Swiss GAAP FER 4), by the indirect or the direct method.</summary>
/// <param name="ledger">The ledger.</param>
public sealed class CashFlowBuilder(StatutoryLedgerReader ledger)
{
    private const string OpeningLine = "cf.open";
    private const string ClosingLine = "cf.close";
    private static readonly string[] NonOperatingGroups = ["cash", "profit", "rounding"];

    /// <summary>Builds the statement.</summary>
    /// <param name="bundle">The statements.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="method">indirect or direct.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public Task<CashFlowStatementDto> BuildAsync(StatementBundle bundle, FiscalYear year, string method, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(year);
        return BuildCoreAsync(bundle, year, method, cancellationToken);
    }

    private static Dictionary<string, decimal> Indirect(StatementBundle bundle, HashSet<string> cash)
    {
        var groups = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var closings = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in bundle.BalanceSheet.Leaves)
        {
            var group = line.CfGroup ?? "wc_other";
            if (cash.Contains(line.Code) || NonOperatingGroups.Contains(group, StringComparer.Ordinal))
            {
                continue;
            }

            var delta = bundle.BalanceSheetExact.Of(line.Code) - bundle.OpeningBalanceSheet.Of(line.Code);
            groups.Accumulate(group, string.Equals(line.Side, "asset", StringComparison.Ordinal) ? -delta : delta);
            closings.Accumulate(group, bundle.BalanceSheetExact.Of(line.Code));
        }

        var definitions = StatutoryReferenceData.Definitions(StatutoryStandards.For(bundle.Standard).Jurisdiction, "income_statement", "total_cost");
        var depreciation = bundle.Report.IncomeLeaves
            .Where(p => definitions.TryGetValue(p.Key, out var line) && string.Equals(line.CfGroup, "noncash", StringComparison.Ordinal))
            .Sum(p => p.Value);
        var fixedClosing = closings.Of("invest_tangible") + closings.Of("invest_intangible");
        var intangibleShare = fixedClosing > 0m
            ? SfMoney.Round(depreciation * SfMoney.Round(closings.Of("invest_intangible") / fixedClosing))
            : 0m;
        var known = (string[])["wc_inventory", "wc_receivables", "wc_payables", "provisions", "invest_tangible", "invest_intangible", "invest_financial", "fin_debt", "fin_equity"];
        return new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["cf.a.profit"] = bundle.IncomeStatement.Totals(bundle.IncomeStatementExact).Of(bundle.Codes.IsProfit),
            ["cf.a.dep"] = depreciation,
            ["cf.a.prov"] = groups.Of("provisions"),
            ["cf.a.inv"] = groups.Of("wc_inventory"),
            ["cf.a.rec"] = groups.Of("wc_receivables"),
            ["cf.a.pay"] = groups.Of("wc_payables"),
            ["cf.a.other"] = groups.Where(p => !known.Contains(p.Key, StringComparer.Ordinal)).Sum(p => p.Value),
            ["cf.b.tang"] = groups.Of("invest_tangible") - (depreciation - intangibleShare),
            ["cf.b.intang"] = groups.Of("invest_intangible") - intangibleShare,
            ["cf.b.fin"] = groups.Of("invest_financial"),
            ["cf.c.debt"] = groups.Of("fin_debt"),
            ["cf.c.equity"] = groups.Of("fin_equity") - bundle.OpeningProfit,
        };
    }

    private async Task<CashFlowStatementDto> BuildCoreAsync(StatementBundle bundle, FiscalYear year, string method, CancellationToken cancellationToken)
    {
        var cash = bundle.BalanceSheet.Leaves
            .Where(l => string.Equals(l.CfGroup, "cash", StringComparison.Ordinal))
            .Select(l => l.Code)
            .ToHashSet(StringComparer.Ordinal);
        var opening = cash.Sum(bundle.OpeningBalanceSheet.Of);
        var closingExact = cash.Sum(bundle.BalanceSheetExact.Of);
        var closingRounded = cash.Sum(bundle.Quadrature.BalanceSheetLeaves.Of);
        var direct = string.Equals(method, StatutoryVocabulary.Direct, StringComparison.Ordinal);
        var leaves = direct
            ? await DirectAsync(bundle, year, cash, cancellationToken).ConfigureAwait(false)
            : Indirect(bundle, cash);

        var explained = leaves
            .Where(p => p.Key.StartsWith("cf.a.", StringComparison.Ordinal) || p.Key.StartsWith("cf.b.", StringComparison.Ordinal) || p.Key.StartsWith("cf.c.", StringComparison.Ordinal))
            .Sum(p => p.Value);
        var unexplained = closingExact - opening - explained;
        if (unexplained != 0m)
        {
            leaves.Accumulate(direct ? "cf.a.payments" : "cf.a.other", unexplained);
        }

        var catalog = new LineCatalog(
            StatutoryReferenceData.Definitions(StatutoryStandards.For(bundle.Standard).Jurisdiction, "cash_flow", method).Values,
            StatutoryStandards.Scheme(bundle.Standard));
        var rounded = RoundingQuadrature.Rounded(catalog, leaves, bundle.Scale);
        rounded[OpeningLine] = SfMoney.Round(opening, bundle.Scale);
        var residual = SfMoney.Round(closingRounded, bundle.Scale) - rounded[OpeningLine] - catalog.Totals(rounded).Of("cf.net");
        rounded["cf.round"] = SfMoney.Round(residual, bundle.Scale);
        var totals = catalog.Totals(rounded);
        return new CashFlowStatementDto
        {
            Method = method,
            Lines = StatementLines.Build(catalog, totals, catalog.Totals(leaves), comparative: null),
            OpeningCash = SfMoney.Text(totals.Of(OpeningLine)),
            ClosingCash = SfMoney.Text(totals.Of(ClosingLine)),
            BalanceSheetCash = SfMoney.Text(SfMoney.Round(closingRounded, bundle.Scale)),
            Unexplained = SfMoney.Text(unexplained),
            Reconciled = totals.Of(ClosingLine) == closingRounded,
            Residual = SfMoney.Text(SfMoney.Round(residual, bundle.Scale)),
            StandardLabel = StatutoryStandards.For(bundle.Standard).CashFlowLabel,
        };
    }

    private async Task<Dictionary<string, decimal>> DirectAsync(StatementBundle bundle, FiscalYear year, HashSet<string> cash, CancellationToken cancellationToken)
    {
        var leaves = ((string[])["cf.a.receipts", "cf.a.payments", "cf.b.tang", "cf.b.intang", "cf.b.fin", "cf.c.debt", "cf.c.equity"])
            .ToDictionary(c => c, _ => 0m, StringComparer.Ordinal);
        var cashAccounts = cash
            .SelectMany(leaf => bundle.Report.Sources.TryGetValue(leaf, out var sources) ? sources : [])
            .Select(s => s.AccountCode)
            .ToHashSet(StringComparer.Ordinal);
        if (cashAccounts.Count == 0)
        {
            return leaves;
        }

        var lines = await ledger.LinesAsync(year.StartDate, year.EndDate, year.CompanyId, cancellationToken).ConfigureAwait(false);
        var cashEntries = lines.Where(l => cashAccounts.Contains(l.Code)).Select(l => l.EntryId).ToHashSet();
        foreach (var line in lines.Where(l => cashEntries.Contains(l.EntryId) && !cashAccounts.Contains(l.Code)))
        {
            var row = new StatutoryAccountBalance(
                line.AccountId, line.Code, line.Name, line.Type, line.ReconciliationType, line.ReportingClass, line.StatutoryCode, 0m, 0m);
            var target = AccountClassifier.GroupOf(bundle.Standard, row) switch
            {
                "invest_tangible" => "cf.b.tang",
                "invest_intangible" => "cf.b.intang",
                "invest_financial" => "cf.b.fin",
                "fin_debt" => "cf.c.debt",
                "fin_equity" => "cf.c.equity",
                "wc_receivables" => "cf.a.receipts",
                _ when string.Equals(line.Type, LedgerAccountTypes.Revenue, StringComparison.Ordinal) => "cf.a.receipts",
                _ => "cf.a.payments",
            };
            leaves[target] += (line.FunctionalCredit ?? line.Credit) - (line.FunctionalDebit ?? line.Debit);
        }

        return leaves;
    }
}
