// <copyright file="CountryVatReturnFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Puts the boxes of a national form and the totals of its figures together as a return.
/// </summary>
public static class CountryVatReturnFactory
{
    /// <summary>
    /// The warning of tax settings without VAT accounts.
    /// </summary>
    public const string NotConfigured = "Configure the output and input VAT accounts in the VAT settings.";

    /// <summary>
    /// Creates a box.
    /// </summary>
    /// <param name="code">The box number.</param>
    /// <param name="description">What the box holds.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="rate">The VAT rate, if the box has one.</param>
    /// <param name="taxableBase">The taxable base, if the box shows it.</param>
    /// <returns>The box.</returns>
    public static CountryVatReturnBoxDto Box(string code, string description, decimal amount, decimal? rate = null, decimal? taxableBase = null) =>
        new(code, description, rate, taxableBase, amount);

    /// <summary>
    /// Creates a return: the VAT balance is the output VAT less the input VAT and the credit brought forward.
    /// </summary>
    /// <param name="form">The form.</param>
    /// <param name="figures">The figures of the period.</param>
    /// <param name="currency">The accounting currency.</param>
    /// <param name="credit">The credit brought forward.</param>
    /// <param name="boxes">The boxes of the form.</param>
    /// <param name="warnings">The warnings of the form.</param>
    /// <returns>The return.</returns>
    public static CountryVatReturnDto Create(
        string form,
        CountryVatFigures figures,
        string currency,
        decimal credit,
        IReadOnlyList<CountryVatReturnBoxDto> boxes,
        IReadOnlyList<string> warnings)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(figures);
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(boxes);
        ArgumentNullException.ThrowIfNull(warnings);
        var balance = figures.OutputTax - figures.InputTax - credit;
        List<string> notes = [];
        if (!figures.Configured)
        {
            notes.Add(NotConfigured);
        }

        notes.AddRange(warnings);
        return new CountryVatReturnDto(
            CountryVatForms.CountryOf(form),
            form,
            LedgerDateFormat.Day(figures.From),
            LedgerDateFormat.Day(figures.To),
            currency,
            boxes,
            figures.OutputTax,
            figures.InputTax,
            credit,
            balance > 0m ? balance : 0m,
            balance < 0m ? -balance : 0m,
            notes);
    }
}
