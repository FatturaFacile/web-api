// <copyright file="VatSettlementCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Calculates a VAT settlement from the ledger lines of its period: output minus input VAT, the credit of the previous settlement, the
/// debit under the minimum that is carried over, the interest of the quarterly periodicity and the minimum payment (Italy). The net
/// tax rate and flat tax rate regimes tax the turnover at the flat rate and forfeit the input VAT. For Swiss tenants the ESTV boxes
/// are filled. No Laravel service source was available, so the rules are designed from the endpoint specs.
/// </summary>
public static class VatSettlementCalculator
{
    /// <summary>
    /// The country that has the minimum payment and the quarterly interest.
    /// </summary>
    public const string ItalianCountry = "IT";

    /// <summary>
    /// The country whose settlements carry the ESTV boxes.
    /// </summary>
    public const string SwissCountry = "CH";

    /// <summary>
    /// The minimum amount an Italian settlement is paid for.
    /// </summary>
    public const decimal MinimumPayment = 25.82m;

    /// <summary>
    /// The interest of the quarterly periodicity in percent.
    /// </summary>
    public const decimal QuarterlyInterestPercent = 1m;

    private const int LastQuarter = 4;

    /// <summary>
    /// Calculates a settlement.
    /// </summary>
    /// <param name="input">The period, the settings, the lines and the previous settlement.</param>
    /// <returns>The figures.</returns>
    public static VatSettlementFigures Calculate(VatCalculationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var settings = input.Settings;
        List<string> warnings = [];
        if (settings.OutputVatAccountIds.Count == 0 || settings.InputVatAccountIds.Count == 0)
        {
            warnings.Add("Configure the output and input VAT accounts in the VAT settings.");
        }

        var ledgerOutput = Round4(input.OutputRows.Sum(r => r.OutputAmount));
        var ledgerInput = Round4(input.InputRows.Sum(r => r.InputAmount));
        var taxable = Round2(input.OutputRows.Where(r => (r.VatRate ?? 0m) > 0m).Sum(r => Signed(r.OutputAmount, r.VatBase)));
        var exempt = Round2(input.OutputRows.Where(r => (r.VatRate ?? 0m) <= 0m).Sum(r => Signed(r.OutputAmount, r.VatBase)));
        var passive = Round2(input.InputRows.Sum(r => Signed(r.InputAmount, r.VatBase)));
        var turnover = Round2(taxable + exempt);
        var gross = Round2(turnover + ledgerOutput);

        var regime = settings.Regime;
        var flatRate = settings.SssRate1 ?? 0m;
        if (!string.Equals(regime, VatPeriodicities.RegimeEffective, StringComparison.Ordinal) && flatRate <= 0m)
        {
            warnings.Add("The flat rate is missing in the VAT settings: the effective regime was used.");
            regime = VatPeriodicities.RegimeEffective;
        }

        var effective = string.Equals(regime, VatPeriodicities.RegimeEffective, StringComparison.Ordinal);
        var output = effective ? ledgerOutput : Round4(gross * flatRate / 100m);
        var deductible = effective ? ledgerInput : 0m;
        var forfeited = effective ? 0m : ledgerInput;
        var adjustment = effective ? 0m : Round4(ledgerOutput - output);

        var previous = input.Previous;
        if (previous is not null && string.Equals(previous.Status, VatSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            warnings.Add($"The previous settlement [{previous.SettlementPeriod}] is not posted yet.");
        }

        var available = previous?.NetVatCredit ?? 0m;
        var carriedDebit = previous is { BelowMinimumPayment: true, PayableAmount: 0m }
            ? Round2(previous.NetVatPayable + previous.PreviousDebit + previous.InterestAmount)
            : 0m;
        var balance = output - deductible;
        var priorUsed = balance > 0m ? Math.Min(available, balance) : 0m;
        var netPayable = balance > 0m ? balance - priorUsed : 0m;
        var credit = balance < 0m ? -balance + available : available - priorUsed;
        var italian = string.Equals(input.Country, ItalianCountry, StringComparison.Ordinal);
        var interest = Interest(italian, input.Range, netPayable);
        var total = Round2(netPayable + carriedDebit + interest);
        var below = italian && total > 0m && total < MinimumPayment;
        var payable = below && settings.CarryOverBelowMinimum ? 0m : total;

        var core = new VatSettlementFigures
        {
            OutputVat = output,
            InputVat = deductible,
            PriorCreditUsed = Round4(priorUsed),
            NetVatPayable = Round4(netPayable),
            NetVatCredit = Round4(credit),
            Turnover = turnover,
            TaxableTurnover = taxable,
            GrossTurnover = gross,
            ExemptTurnover = exempt,
            PassiveOperations = passive,
            PreviousDebit = carriedDebit,
            InterestAmount = interest,
            PayableAmount = payable,
            BelowMinimumPayment = below,
            GrossInputVatForfeited = forfeited,
            FlatRateAdjustmentAmount = adjustment,
            Regime = regime,
            RateBreakdownJson = RateBreakdown(input.OutputRows),
            PreviousSettlementId = previous?.Id,
            Details = string.Create(CultureInfo.InvariantCulture, $"{input.OutputRows.Count} output and {input.InputRows.Count} input VAT lines from {input.Range.From:yyyy-MM-dd} to {input.Range.To:yyyy-MM-dd}."),
        };
        return core with
        {
            WarningsJson = JsonSerializer.Serialize(warnings),
            EstvBoxesJson = string.Equals(input.Country, SwissCountry, StringComparison.Ordinal) ? EstvBoxes(core) : "[]",
        };
    }

    private static decimal Interest(bool italian, VatPeriodRange range, decimal netPayable)
    {
        var quarterly = string.Equals(range.PeriodType, VatPeriodicities.Quarterly, StringComparison.Ordinal) && range.Period < LastQuarter;
        return italian && quarterly && netPayable > 0m ? Round2(netPayable * QuarterlyInterestPercent / 100m) : 0m;
    }

    private static decimal Signed(decimal amount, decimal baseAmount) => amount >= 0m ? baseAmount : -baseAmount;

    private static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal Round4(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static string Amount(decimal value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

    private static string RateBreakdown(IReadOnlyList<VatLedgerRow> rows)
    {
        var groups = rows
            .GroupBy(r => r.VatRate ?? 0m)
            .OrderBy(g => g.Key)
            .Select(g => new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["rate"] = Amount(g.Key, "0.00"),
                ["taxable_amount"] = Amount(Round2(g.Sum(r => Signed(r.OutputAmount, r.VatBase))), "0.00"),
                ["tax_amount"] = Amount(Round4(g.Sum(r => r.OutputAmount)), "0.0000"),
            });
        return JsonSerializer.Serialize(groups);
    }

    private static string EstvBoxes(VatSettlementFigures figures)
    {
        (string Code, decimal Amount)[] boxes =
        [
            ("200", figures.GrossTurnover),
            ("299", figures.TaxableTurnover),
            ("399", figures.OutputVat),
            ("400", figures.InputVat),
            ("479", figures.InputVat),
            ("500", figures.PayableAmount),
            ("510", figures.NetVatCredit),
        ];
        return JsonSerializer.Serialize(boxes.Select(b => new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["code"] = b.Code,
            ["amount"] = Amount(Round2(b.Amount), "0.00"),
        }));
    }
}
