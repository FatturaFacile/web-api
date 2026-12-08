// <copyright file="ItalianVatAnnualCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The pure rules of the annual reconciliation: periodic settlements, pro-rata adjustment (definitive against provisional),
/// credit of the previous year, payments and the comparison with the ledger.
/// </summary>
public static class ItalianVatAnnualCalculator
{
    private const decimal Tolerance = 0.01m;

    private const int Months = 12;

    private const int MonthsPerQuarter = 3;

    /// <summary>Calculates the figures of a year.</summary>
    /// <param name="input">The input.</param>
    /// <returns>The figures.</returns>
    public static ItalianVatAnnualFigures Calculate(ItalianVatAnnualInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        List<VatSettlement> final = [.. input.Settlements.Where(IsFinal).OrderBy(s => s.PeriodFrom)];
        List<ItalianVatAnnualDiagnostic> diagnostics = [];

        var notFinal = input.Settlements.Count - final.Count;
        if (notFinal > 0)
        {
            diagnostics.Add(ItalianVatAnnualDiagnostic.Of(ItalianVatAnnualDiagnostic.SettlementsNotPosted, "count", notFinal));
        }

        var missing = MissingPeriods(final);
        if (missing.Count > 0)
        {
            diagnostics.Add(ItalianVatAnnualDiagnostic.Of(ItalianVatAnnualDiagnostic.PeriodsMissing, "periods", string.Join(',', missing)));
        }

        var (percentage, adjustment) = ProRata(input, diagnostics);
        var output = final.Sum(s => s.OutputVatAmount);
        var deducted = final.Sum(s => s.InputVatAmount);
        var payable = final.Sum(s => s.PayableAmount);
        var paid = final.Sum(s => IsPaid(s) ? s.PayableAmount - s.InterestAmount : 0m);
        var interestPaid = final.Sum(s => IsPaid(s) ? s.InterestAmount : 0m);
        var priorCredit = ItalianVatMoney.Round2(final.Count == 0 ? 0m : final[0].PriorCreditUsed);
        var result = output - deducted - adjustment - priorCredit - paid;

        var difference = ItalianVatMoney.Round2(payable - (paid + interestPaid) - input.LedgerBalance);
        var matches = Math.Abs(difference) < Tolerance;
        var reconciled = matches && diagnostics.Count == 0;
        if (!matches)
        {
            diagnostics.Add(ItalianVatAnnualDiagnostic.Of(ItalianVatAnnualDiagnostic.LedgerDifference, "difference", ItalianVatMoney.Text(difference)));
        }

        return new ItalianVatAnnualFigures
        {
            PeriodsJson = ItalianVatJson.Write(final.ConvertAll(Period)),
            TotalOutputVat = ItalianVatMoney.Round2(output),
            TotalInputVat = ItalianVatMoney.Round2(deducted),
            ProRataPercentage = percentage,
            ProRataAdjustment = ItalianVatMoney.Round2(adjustment),
            PriorYearCredit = priorCredit,
            InterestTotal = ItalianVatMoney.Round2(final.Sum(s => s.InterestAmount)),
            PaidTotal = ItalianVatMoney.Round2(paid + interestPaid),
            AnnualDebit = result > 0m ? ItalianVatMoney.Round2(result) : 0m,
            AnnualCredit = result < 0m ? ItalianVatMoney.Round2(-result) : 0m,
            LedgerBalance = ItalianVatMoney.Round2(input.LedgerBalance),
            Difference = difference,
            IsReconciled = reconciled,
            DiagnosticsJson = ItalianVatJson.Write(diagnostics),
        };
    }

    private static bool IsFinal(VatSettlement settlement) =>
        string.Equals(settlement.Status, VatSettlementStatuses.Posted, StringComparison.Ordinal)
        || string.Equals(settlement.Status, VatSettlementStatuses.Paid, StringComparison.Ordinal);

    private static bool IsPaid(VatSettlement settlement) => settlement.IsPaid && settlement.PayableAmount > 0m;

    private static ItalianVatAnnualPeriod Period(VatSettlement settlement) => new(
        settlement.Id,
        LedgerDateFormat.Day(settlement.PeriodFrom),
        LedgerDateFormat.Day(settlement.PeriodTo),
        ItalianVatMoney.Text(settlement.OutputVatAmount),
        ItalianVatMoney.Text(settlement.InputVatAmount),
        ItalianVatMoney.Text(settlement.InterestAmount),
        ItalianVatMoney.Text(settlement.PayableAmount),
        IsPaid(settlement));

    /// <summary>
    /// The adjustment of the VAT deducted during the year on the purchases registered with pro-rata: what the definitive
    /// percentage allows minus what was deducted with the provisional one. Positive means more VAT to deduct.
    /// </summary>
    /// <param name="input">The input.</param>
    /// <param name="diagnostics">The diagnostics.</param>
    /// <returns>The missing months or the adjustment.</returns>
    private static (int Percentage, decimal Adjustment) ProRata(ItalianVatAnnualInput input, List<ItalianVatAnnualDiagnostic> diagnostics)
    {
        if (input.ProRata is { IsDefinitive: true, DefinitivePercentage: { } definitive })
        {
            var adjustment = input.ProRataPurchases.Sum(e => ItalianVatMoney.Round2(e.VatAmount * definitive / 100m) - e.DeductibleVat);
            return (definitive, adjustment);
        }

        if (input.ProRataPurchases.Count > 0)
        {
            diagnostics.Add(ItalianVatAnnualDiagnostic.Of(ItalianVatAnnualDiagnostic.ProRataNotDefinitive, "year", input.Year));
        }

        return (input.ProRata?.ProvisionalPercentage ?? 100, 0m);
    }

    /// <summary>
    /// The months without a final settlement: each monthly settlement covers one month, otherwise each covers a quarter.
    /// </summary>
    /// <param name="final">The final settlements.</param>
    /// <returns>The missing months or the adjustment.</returns>
    private static List<string> MissingPeriods(List<VatSettlement> final)
    {
        if (final.Count == 0)
        {
            return ["1-12"];
        }

        var monthly = final.Exists(s => s.PeriodFrom.Year == s.PeriodTo.Year && s.PeriodFrom.Month == s.PeriodTo.Month);
        var length = monthly ? 1 : MonthsPerQuarter;
        var covered = final.SelectMany(s => Enumerable.Range(s.PeriodFrom.Month, length)).ToHashSet();
        return [.. Enumerable.Range(1, Months).Where(m => !covered.Contains(m)).Select(m => m.ToString(CultureInfo.InvariantCulture))];
    }
}
