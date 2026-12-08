// <copyright file="ItalianFiscalCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The pure calculation of an Italian invoice, rounded half away from zero to the cent. Order: line net, fund, VAT per
/// rate and natura, withholding, ENASARCO, stamp duty, split payment, amount due.
/// </summary>
public static class ItalianFiscalCalculator
{
    /// <summary>The problem code of options that the flat-rate regime forbids.</summary>
    public const string FlatRateIncompatible = "forfettario_incompatible";

    /// <summary>The problem code of split payment with reverse charge.</summary>
    public const string SplitPaymentIncompatible = "split_payment_incompatible";

    /// <summary>The problem code of split payment without VAT.</summary>
    public const string SplitPaymentRequiresVat = "split_payment_requires_vat";

    /// <summary>The problem code of an unknown natura.</summary>
    public const string InvalidNature = "invalid_natura";

    /// <summary>The problem code of amounts beyond the supported range.</summary>
    public const string AmountOutOfRange = "amount_out_of_range";

    /// <summary>The largest line amount: the Laravel calculator works on 64-bit integers, the same ceilings apply.</summary>
    private const decimal MaxLineProduct = long.MaxValue / 100_000_000m;
    private const decimal MaxPercentProduct = long.MaxValue / 1_000_000m;

    /// <summary>Computes the figures.</summary>
    /// <param name="input">The input.</param>
    /// <returns>The figures.</returns>
    /// <exception cref="FieldRuleViolationException">The options cannot be combined or an amount is too large.</exception>
    public static ItalianFiscalResult Calculate(ItalianFiscalInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        try
        {
            return Compute(input);
        }
        catch (OverflowException)
        {
            throw OutOfRange();
        }
    }

    /// <summary>Gets the commissions still subject to ENASARCO below the annual ceiling.</summary>
    /// <param name="commissions">The commissions of the document.</param>
    /// <param name="ceiling">The annual ceiling.</param>
    /// <param name="alreadySubject">The commissions already invoiced.</param>
    /// <returns>The taxable commissions.</returns>
    public static decimal EnasarcoTaxableAmount(decimal commissions, decimal ceiling, decimal alreadySubject) =>
        Math.Max(0m, Math.Min(commissions, Math.Max(0m, ceiling - alreadySubject)));

    /// <summary>
    /// Gets the contribution on the taxable commissions. The annual minimum is guaranteed on the first contribution-bearing
    /// invoice: the contribution of the year is raised up to the minimum, never beyond it.
    /// </summary>
    /// <param name="taxable">The taxable commissions.</param>
    /// <param name="ratePercent">The rate.</param>
    /// <param name="minimum">The annual minimum.</param>
    /// <param name="alreadyContributed">The contributions already withheld.</param>
    /// <returns>The contribution.</returns>
    public static decimal EnasarcoContributionAmount(decimal taxable, decimal ratePercent, decimal minimum, decimal alreadyContributed)
    {
        var amount = Percent(taxable, ratePercent);
        return taxable <= 0m || minimum <= 0m ? amount : Math.Max(amount, minimum - alreadyContributed);
    }

    private static ItalianFiscalResult Compute(ItalianFiscalInput input)
    {
        var flatRate = string.Equals(input.Regime, ItalianFiscalCatalog.FlatRateRegime, StringComparison.Ordinal);
        Validate(input, flatRate);

        List<ItalianFiscalResultLine> lines = [];
        List<int> zeroRate = [];
        foreach (var line in input.Lines)
        {
            var nature = LineNature(line, input, flatRate);
            var rate = nature is not null ? 0m : Round(line.TaxRate, 2);
            var product = Round(line.Quantity, 4) * Round(line.UnitPrice, 4);
            if (Math.Abs(product) > MaxLineProduct)
            {
                throw OutOfRange();
            }

            var amount = Round(product, 2);
            var net = amount - Percent(amount, line.DiscountPercent);
            if (rate == 0m && nature is null)
            {
                zeroRate.Add(lines.Count + 1);
            }

            lines.Add(new ItalianFiscalResultLine(net, rate, nature, line.WithholdingApplies, line.FundApplies));
        }

        if (input.SplitPayment && !lines.Exists(l => l.TaxRate > 0m))
        {
            throw new FieldRuleViolationException(SplitPaymentRequiresVat, "split_payment", "Split payment requires at least one line with VAT.");
        }

        var netTotal = lines.Sum(l => l.Net);
        var (fundBase, fund, fundRate, fundNature) = Fund(input, lines, flatRate);
        var summary = VatSummary(input, lines, fund, fundRate, fundNature);
        var vat = summary.Sum(r => r.Tax);
        var (withholdingBase, withholding) = Withholding(input, lines, fund);
        var (commissions, enasarcoTaxable, enasarco) = Enasarco(input, lines);

        var stampDutyBase = lines.Where(l => CountsForStampDuty(l.Nature)).Sum(l => l.Net) + (CountsForStampDuty(fundNature) ? fund : 0m);
        var stampDutyApplied = stampDutyBase > ItalianFiscalCatalog.StampDutyThreshold;
        var stampDuty = stampDutyApplied ? ItalianFiscalCatalog.StampDutyAmount : 0m;
        var stampDutyCharged = stampDutyApplied && input.StampDutyChargedToCustomer;
        var gross = netTotal + fund + vat + (stampDutyCharged ? stampDuty : 0m);
        var splitPaymentVat = input.SplitPayment ? vat : 0m;

        return new ItalianFiscalResult
        {
            Input = input,
            Lines = lines,
            VatSummary = summary,
            ZeroRateLinesWithoutNature = zeroRate,
            LegalNotices = flatRate ? ItalianFiscalCatalog.FlatRateLegalNotices : [],
            Net = netTotal,
            FundBase = fundBase,
            Fund = fund,
            FundRate = fundRate,
            FundNature = fundNature,
            Vat = vat,
            StampDutyBase = stampDutyBase,
            StampDutyApplied = stampDutyApplied,
            StampDuty = stampDuty,
            StampDutyCharged = stampDutyCharged,
            Gross = gross,
            WithholdingBase = withholdingBase,
            Withholding = withholding,
            EnasarcoCommissions = commissions,
            EnasarcoTaxable = enasarcoTaxable,
            Enasarco = enasarco,
            SplitPaymentVat = splitPaymentVat,
            Due = gross - withholding - enasarco - splitPaymentVat,
        };
    }

    private static void Validate(ItalianFiscalInput input, bool flatRate)
    {
        if (flatRate)
        {
            if (input.Withholding is not null)
            {
                throw FlatRate("withholding");
            }

            if (input.SplitPayment)
            {
                throw FlatRate("split_payment");
            }

            if (input.ReverseCharge)
            {
                throw FlatRate("reverse_charge");
            }
        }

        if (input.SplitPayment && input.ReverseCharge)
        {
            throw new FieldRuleViolationException(SplitPaymentIncompatible, "split_payment", "Split payment cannot be combined with reverse charge.");
        }

        for (var index = 0; index < input.Lines.Count; index++)
        {
            EnsureNature(input.Lines[index].Nature, string.Create(CultureInfo.InvariantCulture, $"items.{index}.natura"));
        }

        EnsureNature(input.Fund?.Nature, "fund.natura");
    }

    private static void EnsureNature(string? nature, string field)
    {
        if (nature is not null && !ItalianFiscalCatalog.NatureCodes.Contains(nature, StringComparer.Ordinal))
        {
            throw new FieldRuleViolationException(
                InvalidNature,
                field,
                $"The natura code {nature} is not valid.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["natura"] = nature });
        }
    }

    private static string? LineNature(ItalianFiscalLine line, ItalianFiscalInput input, bool flatRate)
    {
        var own = line.Nature ?? (input.ReverseCharge ? ItalianFiscalCatalog.ReverseChargeNature : null);
        return flatRate ? ItalianFiscalCatalog.FlatRateNature : own;
    }

    /// <summary>Without an explicit VAT setting the fund follows the highest rate of its lines, or the first natura.</summary>
    /// <param name="input">The input.</param>
    /// <param name="lines">The computed lines.</param>
    /// <param name="flatRate">Whether the flat-rate regime applies.</param>
    /// <returns>The base, amount, rate and natura.</returns>
    private static (decimal Base, decimal Amount, decimal Rate, string? Nature) Fund(ItalianFiscalInput input, List<ItalianFiscalResultLine> lines, bool flatRate)
    {
        if (input.Fund is not { } settings)
        {
            return (0m, 0m, 0m, null);
        }

        var eligible = lines.Where(l => l.FundApplies).ToList();
        var fundBase = eligible.Sum(l => l.Net);
        var amount = Percent(fundBase, settings.Percent);
        if (flatRate)
        {
            return (fundBase, amount, 0m, ItalianFiscalCatalog.FlatRateNature);
        }

        if (settings.Nature is not null)
        {
            return (fundBase, amount, 0m, settings.Nature);
        }

        if (settings.VatRate is { } vatRate)
        {
            return (fundBase, amount, Round(vatRate, 2), null);
        }

        if (input.ReverseCharge)
        {
            return (fundBase, amount, 0m, ItalianFiscalCatalog.ReverseChargeNature);
        }

        var highest = eligible.Count == 0 ? 0m : eligible.Max(l => l.TaxRate);
        var fallback = eligible.Count == 0 ? null : eligible[0].Nature;
        return (fundBase, amount, highest, highest > 0m ? null : fallback);
    }

    private static List<ItalianFiscalVatRow> VatSummary(ItalianFiscalInput input, List<ItalianFiscalResultLine> lines, decimal fund, decimal fundRate, string? fundNature)
    {
        var entries = lines.ConvertAll(l => (Rate: l.TaxRate, l.Nature, Amount: l.Net));
        if (fund != 0m)
        {
            entries.Add((fundRate, fundNature, fund));
        }

        var payability = string.Equals(input.VatPayability, "D", StringComparison.Ordinal) ? "D" : "I";
        if (input.SplitPayment)
        {
            payability = "S";
        }

        return
        [
            .. entries
                .GroupBy(e => (e.Rate, Nature: e.Nature ?? string.Empty))
                .Select(g =>
                {
                    var taxable = g.Sum(e => e.Amount);
                    var nature = g.Key.Nature.Length == 0 ? null : g.Key.Nature;
                    return new ItalianFiscalVatRow(g.Key.Rate, nature, taxable, Percent(taxable, g.Key.Rate), nature is null ? payability : null);
                }),
        ];
    }

    private static (decimal Base, decimal Amount) Withholding(ItalianFiscalInput input, List<ItalianFiscalResultLine> lines, decimal fund)
    {
        if (input.Withholding is not { } settings)
        {
            return (0m, 0m);
        }

        var includesFund = settings.IncludesFund || input.Fund?.WithholdingApplies == true;
        var eligible = lines.Where(l => l.WithholdingApplies).Sum(l => l.Net);
        var withholdingBase = Percent(eligible + (includesFund ? fund : 0m), settings.TaxablePercent);
        return (withholdingBase, Percent(withholdingBase, settings.Rate));
    }

    private static (decimal Commissions, decimal Taxable, decimal Amount) Enasarco(ItalianFiscalInput input, List<ItalianFiscalResultLine> lines)
    {
        if (input.Enasarco is not { } settings)
        {
            return (0m, 0m, 0m);
        }

        var commissions = lines.Where(l => l.WithholdingApplies).Sum(l => l.Net);
        var taxable = EnasarcoTaxableAmount(commissions, settings.AnnualMaximumCommission, settings.YtdCommissions);
        var contribution = EnasarcoContributionAmount(taxable, settings.Rate, settings.AnnualMinimumContribution, settings.YtdContribution);
        return (commissions, taxable, contribution);
    }

    private static bool CountsForStampDuty(string? nature) => nature is not null && ItalianFiscalCatalog.StampDutyNatureCodes.Contains(nature, StringComparer.Ordinal);

    private static decimal Percent(decimal amount, decimal rate)
    {
        var rounded = Round(rate, 2);
        return Math.Abs(amount * rounded) > MaxPercentProduct * 100m ? throw OutOfRange() : Round(amount * rounded / 100m, 2);
    }

    private static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);

    private static FieldRuleViolationException OutOfRange() => new(AmountOutOfRange, "items", "An amount is too large to be calculated.");

    private static FieldRuleViolationException FlatRate(string field) =>
        new(FlatRateIncompatible, field, "Withholding tax, split payment and reverse charge are not allowed under the flat-rate regime (RF19).");
}
