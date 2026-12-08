// <copyright file="FiscalPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The fiscal preview of an unsaved invoice.
/// </summary>
/// <param name="Totals">The totals.</param>
/// <param name="VatSummary">The VAT summary.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Fund">The fund.</param>
/// <param name="Withholding">The withholding.</param>
/// <param name="Enasarco">The ENASARCO contribution.</param>
/// <param name="StampDuty">The stamp duty.</param>
/// <param name="SplitPayment">Whether the split payment applies.</param>
/// <param name="LegalNotices">The legal notices.</param>
/// <param name="Warnings">The warnings.</param>
public sealed record FiscalPreviewDto(
    FiscalPreviewTotalsDto Totals,
    IReadOnlyList<FiscalPreviewVatRowDto> VatSummary,
    IReadOnlyList<FiscalPreviewLineDto> Lines,
    FiscalPreviewFundDto? Fund,
    FiscalPreviewWithholdingDto? Withholding,
    FiscalPreviewEnasarcoDto? Enasarco,
    FiscalPreviewStampDutyDto StampDuty,
    bool SplitPayment,
    IReadOnlyList<string> LegalNotices,
    IReadOnlyList<string> Warnings)
{
    /// <summary>Maps the calculation.</summary>
    /// <param name="result">The calculation.</param>
    /// <param name="warnings">The translated warnings.</param>
    /// <returns>The DTO.</returns>
    public static FiscalPreviewDto From(ItalianFiscalResult result, IReadOnlyList<string> warnings)
    {
        ArgumentNullException.ThrowIfNull(result);
        var fund = result.Input.Fund;
        var withholding = result.Input.Withholding;
        var enasarco = result.Input.Enasarco;
        var fundDto = fund is null
            ? null
            : new FiscalPreviewFundDto(fund.Type, fund.Percent, result.FundBase, result.Fund, result.FundRate, result.FundNature, fund.WithholdingApplies);
        var withholdingDto = withholding is null
            ? null
            : new FiscalPreviewWithholdingDto(withholding.Type, withholding.Reason, withholding.Rate, withholding.TaxablePercent, result.WithholdingIncludesFund, result.WithholdingBase, result.Withholding);
        var enasarcoDto = enasarco is null
            ? null
            : new FiscalPreviewEnasarcoDto(enasarco.Rate, result.EnasarcoCommissions, result.EnasarcoTaxable, result.Enasarco, enasarco.AnnualMaximumCommission, enasarco.YtdCommissions);
        return new FiscalPreviewDto(
            new FiscalPreviewTotalsDto(
                result.Net,
                result.Fund,
                result.TaxableVat,
                result.Vat,
                result.StampDutyCharged ? result.StampDuty : 0m,
                result.Gross,
                result.Withholding,
                result.Enasarco,
                result.SplitPaymentVat,
                result.Due),
            [.. result.VatSummary.Select(r => new FiscalPreviewVatRowDto(r.Rate, r.Nature, r.Taxable, r.Tax, r.Payability))],
            [.. result.Lines.Select(l => new FiscalPreviewLineDto(l.Net, l.TaxRate, l.Nature))],
            fundDto,
            withholdingDto,
            enasarcoDto,
            new FiscalPreviewStampDutyDto(result.StampDutyApplied, result.StampDuty, result.StampDutyCharged, result.StampDutyBase),
            result.Input.SplitPayment,
            result.LegalNotices,
            warnings);
    }
}
