// <copyright file="RoundingQuadrature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Rounds the statements and keeps their totals in balance.</summary>
public static class RoundingQuadrature
{
    /// <summary>Rounds the balance sheet and the income statement.</summary>
    /// <param name="balanceSheet">The balance sheet catalogue.</param>
    /// <param name="incomeStatement">The income statement catalogue.</param>
    /// <param name="balanceLeaves">The exact balance sheet leaves.</param>
    /// <param name="incomeLeaves">The exact income statement leaves.</param>
    /// <param name="codes">The rounding lines.</param>
    /// <param name="scale">The decimals kept.</param>
    /// <returns>The result.</returns>
    public static QuadratureResult Apply(
        LineCatalog balanceSheet,
        LineCatalog incomeStatement,
        IReadOnlyDictionary<string, decimal> balanceLeaves,
        IReadOnlyDictionary<string, decimal> incomeLeaves,
        RoundingCodes codes,
        int scale)
    {
        ArgumentNullException.ThrowIfNull(balanceSheet);
        ArgumentNullException.ThrowIfNull(incomeStatement);
        ArgumentNullException.ThrowIfNull(codes);
        var profit = SfMoney.Round(incomeStatement.Totals(incomeLeaves).Of(codes.IsProfit), scale);
        var income = Rounded(incomeStatement, incomeLeaves, scale);
        income[codes.IsRoundIncome] = 0m;
        income[codes.IsRoundCost] = 0m;
        var incomeResidual = profit - incomeStatement.Totals(income).Of(codes.IsProfit);
        income[codes.IsRoundIncome] = Math.Max(incomeResidual, 0m);
        income[codes.IsRoundCost] = Math.Max(-incomeResidual, 0m);

        var balance = Rounded(balanceSheet, balanceLeaves, scale);
        balance[codes.BsProfit] = profit;
        balance[codes.BsReserve] = 0m;
        var totals = balanceSheet.Totals(balance);
        var balanceResidual = totals.Of(codes.BsAssets) - totals.Of(codes.BsLiabilities);
        balance[codes.BsReserve] = SfMoney.Round(balanceResidual, scale);
        return new QuadratureResult(
            balance,
            income,
            balanceSheet.Totals(balance),
            incomeStatement.Totals(income),
            SfMoney.Round(incomeResidual, scale),
            SfMoney.Round(balanceResidual, scale));
    }

    /// <summary>Rounds the leaves of a statement.</summary>
    /// <param name="catalog">The catalogue.</param>
    /// <param name="leaves">The exact leaves.</param>
    /// <param name="scale">The decimals kept.</param>
    /// <returns>The rounded leaves.</returns>
    internal static Dictionary<string, decimal> Rounded(LineCatalog catalog, IReadOnlyDictionary<string, decimal> leaves, int scale)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return catalog.Leaves.ToDictionary(l => l.Code, l => SfMoney.Round(leaves.Of(l.Code), scale), StringComparer.Ordinal);
    }
}
