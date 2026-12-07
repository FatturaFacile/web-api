// <copyright file="CountryVatFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// The VAT of a period grouped by rate: what the national return forms are filled from.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Output">The output VAT by rate, lowest rate first.</param>
/// <param name="Input">The input VAT by rate, lowest rate first.</param>
/// <param name="Configured">Whether the tax settings name output and input VAT accounts.</param>
public sealed record CountryVatFigures(DateOnly From, DateOnly To, IReadOnlyList<VatRateAmount> Output, IReadOnlyList<VatRateAmount> Input, bool Configured)
{
    /// <summary>
    /// Gets the output VAT of every rate.
    /// </summary>
    public decimal OutputTax => Output.Sum(r => r.Tax);

    /// <summary>
    /// Gets the input VAT of every rate.
    /// </summary>
    public decimal InputTax => Input.Sum(r => r.Tax);

    /// <summary>
    /// Gets the taxable base of the output VAT of every rate (the exempt operations included).
    /// </summary>
    public decimal OutputBase => Output.Sum(r => r.Base);

    /// <summary>
    /// Gets the taxable base of the input VAT of every rate.
    /// </summary>
    public decimal InputBase => Input.Sum(r => r.Base);

    /// <summary>
    /// Groups the lines of a ledger that were posted between two days.
    /// </summary>
    /// <param name="ledger">The lines.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The figures of the days.</returns>
    public static CountryVatFigures FromLedger(CountryVatLedger ledger, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        var output = ledger.OutputRows.Where(r => r.PostingDate >= from && r.PostingDate <= to);
        var input = ledger.InputRows.Where(r => r.PostingDate >= from && r.PostingDate <= to);
        return new CountryVatFigures(from, to, Group(output, r => r.OutputAmount), Group(input, r => r.InputAmount), ledger.Configured);
    }

    /// <summary>
    /// Adds up the figures of several periods (the quarters of a year).
    /// </summary>
    /// <param name="from">The first day of the whole.</param>
    /// <param name="to">The last day of the whole.</param>
    /// <param name="parts">The periods.</param>
    /// <returns>The figures of the whole, with the amounts of the same rate added.</returns>
    public static CountryVatFigures Merge(DateOnly from, DateOnly to, IReadOnlyCollection<CountryVatFigures> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        return new CountryVatFigures(
            from,
            to,
            Merge(parts.SelectMany(p => p.Output)),
            Merge(parts.SelectMany(p => p.Input)),
            parts.Count > 0 && parts.All(p => p.Configured));
    }

    /// <summary>
    /// Gets the output amounts of one rate.
    /// </summary>
    /// <param name="rate">The rate in percent.</param>
    /// <returns>The amounts, or zeros when nothing was posted at the rate.</returns>
    public VatRateAmount OutputAt(decimal rate) => Output.FirstOrDefault(r => r.Rate == rate) ?? new VatRateAmount(rate, 0m, 0m);

    /// <summary>
    /// Gets the output amounts of the exempt operations: the lines without a rate or with the rate zero.
    /// </summary>
    /// <returns>The sum of the amounts.</returns>
    public VatRateAmount OutputExempt() => VatRateAmount.Sum(Output.Where(r => r.Rate <= 0m));

    /// <summary>
    /// Gets the output amounts of the taxed rates that a form does not list.
    /// </summary>
    /// <param name="listed">The rates the form lists.</param>
    /// <returns>The sum of the amounts of the other rates above zero.</returns>
    public VatRateAmount OutputOther(params decimal[] listed)
    {
        ArgumentNullException.ThrowIfNull(listed);
        return VatRateAmount.Sum(Output.Where(r => r.Rate > 0m && !listed.Contains(r.Rate)));
    }

    private static List<VatRateAmount> Group(IEnumerable<VatLedgerRow> rows, Func<VatLedgerRow, decimal> tax)
    {
        var groups = rows.GroupBy(r => r.VatRate ?? 0m).OrderBy(g => g.Key);
        return [.. groups.Select(g => new VatRateAmount(g.Key, Round(g.Sum(r => tax(r) >= 0m ? r.VatBase : -r.VatBase)), Round(g.Sum(tax))))];
    }

    private static List<VatRateAmount> Merge(IEnumerable<VatRateAmount> amounts)
    {
        var groups = amounts.GroupBy(a => a.Rate).OrderBy(g => g.Key);
        return [.. groups.Select(g => new VatRateAmount(g.Key, g.Sum(a => a.Base), g.Sum(a => a.Tax)))];
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
