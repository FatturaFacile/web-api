// <copyright file="ProfitAllocationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Proposes the allocation of the result: 5% to the legal reserve up to 20% of the share capital.</summary>
public static class ProfitAllocationCalculator
{
    private const decimal Rate = 0.05m;
    private const decimal Cap = 0.20m;

    /// <summary>Computes the proposal from the statements of a dossier.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="bundle">The statements.</param>
    /// <returns>The proposal.</returns>
    public static ProfitAllocationDto Propose(StatutoryDossier dossier, StatementBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(bundle);
        var strategy = StatutoryStandards.For(bundle.Standard);
        var italian = string.Equals(strategy.Jurisdiction, "IT", StringComparison.Ordinal);
        var totals = bundle.Quadrature.BalanceSheetTotals;
        var inputs = StatutoryJson.Read<AllocationInputs>(dossier.AllocationInputsJson) ?? new AllocationInputs();
        var profit = SfMoney.Round(bundle.Quadrature.IncomeStatementTotals.Of(bundle.Codes.IsProfit));
        var shareCapital = dossier.ShareCapital ?? totals.Of(italian ? "it.bs.pn.i" : "ch.bs.share_capital");
        var legal = totals.Of(italian ? "it.bs.pn.iv" : "ch.bs.legal_profit_res");
        var carried = inputs.CarriedForward ?? totals.Of(italian ? "it.bs.pn.viii" : "ch.bs.retained");
        return Calculate(strategy.AllocationArticle, profit, carried, shareCapital, legal, inputs);
    }

    /// <summary>Computes a proposal.</summary>
    /// <param name="article">The article of law.</param>
    /// <param name="profit">The net result.</param>
    /// <param name="carried">The result carried forward.</param>
    /// <param name="shareCapital">The share capital.</param>
    /// <param name="legalReserve">The legal reserve.</param>
    /// <param name="inputs">The wishes.</param>
    /// <returns>The proposal.</returns>
    public static ProfitAllocationDto Calculate(string article, decimal profit, decimal carried, decimal shareCapital, decimal legalReserve, AllocationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var balanceSheetProfit = profit + carried;
        var cap = SfMoney.Round(shareCapital * Cap);
        var room = Math.Max(cap - legalReserve, 0m);
        var allocation = profit > 0m ? Math.Min(SfMoney.Round(profit * Rate), room) : 0m;
        var distributable = balanceSheetProfit > 0m ? balanceSheetProfit - allocation : 0m;
        var dividends = Math.Max(SfMoney.Round(inputs.Dividends ?? 0m), 0m);
        var others = Math.Max(SfMoney.Round(inputs.OtherReserves ?? 0m), 0m);
        return new ProfitAllocationDto
        {
            Article = article,
            NetProfit = SfMoney.Text(profit),
            CarriedForwardIn = SfMoney.Text(carried),
            BalanceSheetProfit = SfMoney.Text(balanceSheetProfit),
            ShareCapital = SfMoney.Text(shareCapital),
            LegalReserveCap = SfMoney.Text(cap),
            LegalReserveExisting = SfMoney.Text(legalReserve),
            LegalReserveRoom = SfMoney.Text(room),
            LegalReserveAllocation = SfMoney.Text(allocation),
            LegalReserveCapReached = room <= 0m,
            Dividends = SfMoney.Text(dividends),
            OtherReserves = SfMoney.Text(others),
            CarriedForwardOut = SfMoney.Text(balanceSheetProfit - allocation - dividends - others),
            Warnings = dividends + others > distributable ? ["allocation_exceeds_distributable"] : [],
        };
    }
}
