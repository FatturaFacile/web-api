// <copyright file="ItalianFiscalResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// Every fiscal figure of an invoice. Gross is the document total (net, fund, VAT and the stamp duty charged to the
/// customer); due is the amount to pay (gross less withholding, ENASARCO and split payment VAT).
/// </summary>
public sealed record ItalianFiscalResult
{
    /// <summary>Gets the resolved input.</summary>
    public required ItalianFiscalInput Input { get; init; }

    /// <summary>Gets the lines.</summary>
    public required IReadOnlyList<ItalianFiscalResultLine> Lines { get; init; }

    /// <summary>Gets the VAT summary.</summary>
    public required IReadOnlyList<ItalianFiscalVatRow> VatSummary { get; init; }

    /// <summary>Gets the indexes (1-based) of the lines at 0% without a natura.</summary>
    public required IReadOnlyList<int> ZeroRateLinesWithoutNature { get; init; }

    /// <summary>Gets the legal notices.</summary>
    public required IReadOnlyList<string> LegalNotices { get; init; }

    /// <summary>Gets the net total.</summary>
    public decimal Net { get; init; }

    /// <summary>Gets the base of the fund.</summary>
    public decimal FundBase { get; init; }

    /// <summary>Gets the fund.</summary>
    public decimal Fund { get; init; }

    /// <summary>Gets the VAT rate of the fund.</summary>
    public decimal FundRate { get; init; }

    /// <summary>Gets the natura of the fund.</summary>
    public string? FundNature { get; init; }

    /// <summary>Gets the VAT.</summary>
    public decimal Vat { get; init; }

    /// <summary>Gets the amount counting towards the stamp duty threshold.</summary>
    public decimal StampDutyBase { get; init; }

    /// <summary>Gets a value indicating whether the stamp duty is due.</summary>
    public bool StampDutyApplied { get; init; }

    /// <summary>Gets the stamp duty.</summary>
    public decimal StampDuty { get; init; }

    /// <summary>Gets a value indicating whether the stamp duty is charged to the customer.</summary>
    public bool StampDutyCharged { get; init; }

    /// <summary>Gets the document total.</summary>
    public decimal Gross { get; init; }

    /// <summary>Gets the base of the withholding.</summary>
    public decimal WithholdingBase { get; init; }

    /// <summary>Gets the withholding.</summary>
    public decimal Withholding { get; init; }

    /// <summary>Gets the ENASARCO commissions.</summary>
    public decimal EnasarcoCommissions { get; init; }

    /// <summary>Gets the commissions below the annual ceiling.</summary>
    public decimal EnasarcoTaxable { get; init; }

    /// <summary>Gets the ENASARCO contribution.</summary>
    public decimal Enasarco { get; init; }

    /// <summary>Gets the VAT the public administration pays to the treasury.</summary>
    public decimal SplitPaymentVat { get; init; }

    /// <summary>Gets the amount to pay.</summary>
    public decimal Due { get; init; }

    /// <summary>Gets the taxable amounts of the summary rows that carry VAT.</summary>
    public decimal TaxableVat => VatSummary.Where(r => r.Rate > 0m).Sum(r => r.Taxable);

    /// <summary>Gets a value indicating whether the withholding base includes the fund.</summary>
    public bool WithholdingIncludesFund => Input.Withholding?.IncludesFund == true || Input.Fund?.WithholdingApplies == true;
}
