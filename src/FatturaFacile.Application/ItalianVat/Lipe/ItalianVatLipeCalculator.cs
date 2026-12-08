// <copyright file="ItalianVatLipeCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The pure rules of the quarter: which settlements cover it and what they add up to.
/// </summary>
public static class ItalianVatLipeCalculator
{
    private const int MonthsPerQuarter = 3;

    /// <summary>Checks that the final settlements of a quarter cover it: three monthly ones or one quarterly one.</summary>
    /// <param name="settlements">The final Italian settlements that start in the quarter.</param>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter.</param>
    /// <returns>The settlements in period order.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The quarter is not completely settled.</exception>
    public static IReadOnlyList<VatSettlement> Covering(IEnumerable<VatSettlement> settlements, int year, int quarter)
    {
        ArgumentNullException.ThrowIfNull(settlements);
        List<VatSettlement> ordered = [.. settlements.OrderBy(s => s.PeriodFrom)];
        var quarterly = ordered.Exists(s => !ItalianVatLipeDataFactory.IsMonthly(s));
        if (quarterly && ordered.Count == 1)
        {
            return ordered;
        }

        var months = ordered.Select(s => s.PeriodFrom.Month).ToHashSet();
        List<int> missing = [.. Enumerable.Range(((quarter - 1) * MonthsPerQuarter) + 1, MonthsPerQuarter).Where(m => !months.Contains(m))];

        return ordered.Count == 0 || missing.Count > 0 || quarterly
            ? throw ItalianVatRefusals.LipeIncomplete(year, quarter, string.Join(',', missing.Select(m => m.ToString(CultureInfo.InvariantCulture))))
            : ordered;
    }

    /// <summary>Adds up the settlements.</summary>
    /// <param name="settlements">The settlements in period order.</param>
    /// <returns>The totals.</returns>
    public static ItalianVatLipeTotals Totals(IReadOnlyList<VatSettlement> settlements)
    {
        ArgumentNullException.ThrowIfNull(settlements);
        var output = ItalianVatMoney.Round2(settlements.Sum(s => s.OutputVatAmount));
        var input = ItalianVatMoney.Round2(settlements.Sum(s => s.InputVatAmount));
        return new ItalianVatLipeTotals(
            ItalianVatMoney.Text(settlements.Sum(s => s.TaxableTurnover)),
            ItalianVatMoney.Text(settlements.Sum(s => s.PassiveOperations)),
            ItalianVatMoney.Text(output),
            ItalianVatMoney.Text(input),
            ItalianVatMoney.Text(output - input),
            ItalianVatMoney.Text(settlements.Sum(s => s.PreviousDebit)),
            ItalianVatMoney.Text(settlements.Count == 0 ? 0m : settlements[0].PriorCreditUsed),
            ItalianVatMoney.Text(settlements.Sum(s => s.InterestAmount)),
            ItalianVatMoney.Text(settlements.Sum(s => s.PayableAmount)));
    }
}
