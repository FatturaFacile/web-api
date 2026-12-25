// <copyright file="IndicatorService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Builds the figures of a dossier from its statements and subledgers and computes its indicators.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="dueDates">The open items.</param>
/// <param name="leases">The leases.</param>
/// <param name="translator">The dictionary.</param>
public sealed class IndicatorService(DossierAccess access, DueDateSchedule dueDates, LeaseRegister leases, ITranslator translator)
{
    /// <summary>Computes the indicators.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="whatIf">The simulation parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The indicators.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the statements were not generated.</exception>
    public Task<IndicatorsDto> ComputeAsync(StatutoryDossier dossier, WhatIf whatIf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(whatIf);
        return ComputeCoreAsync(dossier, whatIf, cancellationToken);
    }

    private static Dictionary<string, decimal> Figures(StatementBundle bundle)
    {
        var balance = bundle.Quadrature.BalanceSheetTotals;
        var income = bundle.Quadrature.IncomeStatementTotals;
        decimal Assets(params string[] codes) => codes.Sum(balance.Of);
        decimal Depreciation(string code) => SfMoney.Round(bundle.Report.IncomeLeaves.Of(code), bundle.Scale);
        if (string.Equals(StatutoryStandards.For(bundle.Standard).Jurisdiction, "IT", StringComparison.Ordinal))
        {
            return new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["revenue"] = income.Of("it.is.a.1"),
                ["ebit"] = income.Of("it.is.diff"),
                ["net_profit"] = income.Of("it.is.profit"),
                ["financial_charges"] = income.Of("it.is.c.17"),
                ["depreciation"] = Depreciation("it.is.b.10"),
                ["total_assets"] = Assets("it.bs.assets"),
                ["equity"] = Assets("it.bs.pn"),
                ["share_capital"] = Assets("it.bs.pn.i"),
                ["current_assets"] = Assets("it.bs.c"),
                ["inventories"] = Assets("it.bs.c.i"),
                ["cash"] = Assets("it.bs.c.iv"),
                ["current_liabilities"] = Assets("it.bs.deb"),
                ["total_debt"] = Assets("it.bs.deb"),
                ["financial_debt"] = Assets("it.bs.deb.4", "it.bs.deb.5"),
                ["short_term_financial_debt"] = Assets("it.bs.deb.4", "it.bs.deb.5"),
                ["tax_social_debt"] = Assets("it.bs.deb.12", "it.bs.deb.13"),
                ["tax"] = income.Of("it.is.tax"),
            };
        }

        var prefix = bundle.Codes.IsProfit[..^"profit".Length];
        return new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["revenue"] = income.Of(prefix + "rev"),
            ["ebit"] = income.Of(prefix + "ebit"),
            ["net_profit"] = income.Of(prefix + "profit"),
            ["financial_charges"] = income.Of(prefix + "fin_exp"),
            ["depreciation"] = Depreciation("ch.is.tc.depr"),
            ["total_assets"] = Assets("ch.bs.assets"),
            ["equity"] = Assets("ch.bs.equity"),
            ["share_capital"] = Assets("ch.bs.share_capital"),
            ["current_assets"] = Assets("ch.bs.ca"),
            ["inventories"] = Assets("ch.bs.inventory"),
            ["cash"] = Assets("ch.bs.cash"),
            ["current_liabilities"] = Assets("ch.bs.stl"),
            ["total_debt"] = Assets("ch.bs.debt"),
            ["financial_debt"] = Assets("ch.bs.st_debt", "ch.bs.lt_debt", "ch.bs.other_lt_pay"),
            ["short_term_financial_debt"] = Assets("ch.bs.st_debt"),
            ["tax_social_debt"] = 0m,
            ["legal_capital_base"] = Assets("ch.bs.share_capital", "ch.bs.legal_cap_res", "ch.bs.legal_profit_res"),
            ["tax"] = income.Of(prefix + "tax"),
        };
    }

    private async Task<IndicatorsDto> ComputeCoreAsync(StatutoryDossier dossier, WhatIf whatIf, CancellationToken cancellationToken)
    {
        var bundle = StatementStore.Read(dossier);
        var year = await access.YearAsync(dossier.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var figures = Figures(bundle);
        const decimal Share = RatioEngine.HorizonMonths / 12m;
        figures["expected_cash_flow_6m"] = SfMoney.Round((figures["ebit"] + figures["depreciation"] - figures["tax"]) * Share);
        figures["opening_liquidity"] = figures["cash"];
        var (_, _, payables) = await dueDates.MaturitiesAsync(year.EndDate, cancellationToken).ConfigureAwait(false);
        var table = await leases.TableAsync(year.StartDate, year.EndDate, cancellationToken).ConfigureAwait(false);
        figures["debt_service_payables"] = payables;
        figures["debt_service_leases"] = SfMoney.Parse(table["due_6m"]?.ToString());
        figures["debt_service_financial"] = SfMoney.Round(figures["short_term_financial_debt"] * Share);
        figures["debt_service_6m"] = figures["debt_service_payables"] + figures["debt_service_leases"] + figures["debt_service_financial"];
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var family = StatutoryStandards.For(dossier.AccountingStandard).Jurisdiction;
        return RatioEngine.Compute(family, new FinancialSnapshot(figures), whatIf, texts);
    }
}
