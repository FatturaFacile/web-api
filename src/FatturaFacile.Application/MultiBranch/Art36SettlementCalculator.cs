// <copyright file="Art36SettlementCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ItalianVat;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The arithmetic of the periodic VAT settlement of the separate activities.</summary>
public static class Art36SettlementCalculator
{
    /// <summary>The smallest amount that is paid; a smaller debit is carried forward.</summary>
    public const decimal MinimumPayable = 25.82m;

    /// <summary>The interest of the quarterly settlements, except the fourth, in percent.</summary>
    public const decimal QuarterlyInterestPct = 1m;

    /// <summary>The periodicity of a monthly settlement.</summary>
    public const string Monthly = "monthly";

    /// <summary>The periodicity of a quarterly settlement.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>Settles one activity.</summary>
    /// <param name="salesTaxable">The taxable sales.</param>
    /// <param name="purchasesTaxable">The taxable purchases.</param>
    /// <param name="outputVat">The output VAT.</param>
    /// <param name="inputVat">The input VAT the pro-rata of the activity still applies to.</param>
    /// <param name="proRataPct">The pro-rata of the activity.</param>
    /// <param name="inputVatAlreadyDeducted">The input VAT already reduced by a pro-rata in the register.</param>
    /// <returns>The figures.</returns>
    public static Art36ActivityFiguresDto SettleActivity(decimal salesTaxable, decimal purchasesTaxable, decimal outputVat, decimal inputVat, decimal proRataPct, decimal inputVatAlreadyDeducted)
    {
        var output = ItalianVatMoney.Round2(outputVat);
        var already = ItalianVatMoney.Round2(inputVatAlreadyDeducted);
        var registered = ItalianVatMoney.Round2(inputVat) + already;
        var deducted = ItalianVatMoney.Round2(ItalianVatMoney.Round2(inputVat) * Math.Clamp(proRataPct, 0m, 100m) / 100m) + already;
        var balance = output - deducted;
        return new Art36ActivityFiguresDto
        {
            Vp2SalesTaxable = ItalianVatMoney.Round2(salesTaxable),
            Vp3PurchasesTaxable = ItalianVatMoney.Round2(purchasesTaxable),
            Vp4OutputVat = output,
            Vp5InputVatRegistered = registered,
            ProRataPct = ItalianVatMoney.Round2(proRataPct),
            Vp5InputVatDeducted = deducted,
            InputVatNotDeductible = registered - deducted,
            Vp6PeriodBalance = balance,
            Balance = balance,
        };
    }

    /// <summary>Consolidates the activities of a period.</summary>
    /// <param name="activities">The figures of the activities.</param>
    /// <param name="periodType">"monthly" or "quarterly".</param>
    /// <param name="period">The month or quarter.</param>
    /// <param name="debitCarriedForward">The debit of the previous period.</param>
    /// <param name="creditCarriedForward">The credit of the previous period.</param>
    /// <returns>The consolidated figures.</returns>
    public static Art36ConsolidatedDto Consolidate(IReadOnlyCollection<Art36ActivityFiguresDto> activities, string periodType, int period, decimal debitCarriedForward, decimal creditCarriedForward)
    {
        ArgumentNullException.ThrowIfNull(activities);
        var debit = ItalianVatMoney.Round2(debitCarriedForward);
        var credit = ItalianVatMoney.Round2(creditCarriedForward);
        var balance = activities.Sum(a => a.Balance) + debit - credit;
        var interest = string.Equals(periodType, Quarterly, StringComparison.Ordinal) && period < 4 && balance > 0m
            ? ItalianVatMoney.Round2(balance * QuarterlyInterestPct / 100m)
            : 0m;
        var due = balance + interest;
        var payable = due >= MinimumPayable;
        var vp = new Art36VpDto
        {
            Vp2SalesTaxable = activities.Sum(a => a.Vp2SalesTaxable),
            Vp3PurchasesTaxable = activities.Sum(a => a.Vp3PurchasesTaxable),
            Vp4OutputVat = activities.Sum(a => a.Vp4OutputVat),
            Vp5InputVatDeducted = activities.Sum(a => a.Vp5InputVatDeducted),
            Vp6PeriodBalance = activities.Sum(a => a.Vp6PeriodBalance),
            Vp7DebitCarriedForward = activities.Sum(a => a.Vp7DebitCarriedForward) + debit,
            Vp8CreditCarriedForward = activities.Sum(a => a.Vp8CreditCarriedForward) + credit,
            Vp11Interest = interest,
            Vp14VatDue = Math.Max(due, 0m),
            Vp14VatCredit = Math.Max(-due, 0m),
        };
        var f24 = new Art36F24Dto
        {
            TaxCode = F24TaxCode(periodType, period),
            PeriodType = periodType,
            Period = period,
            AmountDue = payable ? due : 0m,
            AmountCredit = Math.Max(-due, 0m),
            CarriedForwardDebit = due > 0m && !payable ? due : 0m,
            Payable = payable,
        };
        return new Art36ConsolidatedDto(vp, f24);
    }

    /// <summary>Gets the F24 tax code of a periodic VAT payment.</summary>
    /// <param name="periodType">"monthly" or "quarterly".</param>
    /// <param name="period">The month or quarter.</param>
    /// <returns>The tax code.</returns>
    public static string F24TaxCode(string periodType, int period)
    {
        var quarter = period >= 4 ? 6099 : 6030 + Math.Max(1, period);
        var code = string.Equals(periodType, Monthly, StringComparison.Ordinal) ? 6000 + Math.Clamp(period, 1, 12) : quarter;
        return code.ToString(CultureInfo.InvariantCulture);
    }
}
