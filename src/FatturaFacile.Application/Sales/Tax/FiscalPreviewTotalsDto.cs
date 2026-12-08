// <copyright file="FiscalPreviewTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The totals of the preview.
/// </summary>
/// <param name="Net">The net total.</param>
/// <param name="Fund">The fund.</param>
/// <param name="TaxableVat">The amounts that carry VAT.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="StampDuty">The stamp duty charged to the customer.</param>
/// <param name="Gross">The document total.</param>
/// <param name="Withholding">The withholding.</param>
/// <param name="Enasarco">The ENASARCO contribution.</param>
/// <param name="SplitPaymentVat">The VAT paid to the treasury.</param>
/// <param name="Due">The amount to pay.</param>
public sealed record FiscalPreviewTotalsDto(
    [property: FixedScaleDecimal(2)] decimal Net,
    [property: FixedScaleDecimal(2)] decimal Fund,
    [property: FixedScaleDecimal(2)] decimal TaxableVat,
    [property: FixedScaleDecimal(2)] decimal Vat,
    [property: FixedScaleDecimal(2)] decimal StampDuty,
    [property: FixedScaleDecimal(2)] decimal Gross,
    [property: FixedScaleDecimal(2)] decimal Withholding,
    [property: FixedScaleDecimal(2)] decimal Enasarco,
    [property: FixedScaleDecimal(2)] decimal SplitPaymentVat,
    [property: FixedScaleDecimal(2)] decimal Due);
