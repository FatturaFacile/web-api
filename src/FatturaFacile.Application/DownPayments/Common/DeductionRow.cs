// <copyright file="DeductionRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What the final invoice deducts of one advance invoice at one VAT rate.
/// </summary>
/// <param name="LinkId">The link of the advance invoice.</param>
/// <param name="AdvanceItemId">The line of the advance invoice at the rate.</param>
/// <param name="AdvanceInvoiceNumber">The number of the advance invoice.</param>
/// <param name="AdvanceInvoiceDate">The date of the advance invoice.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="Net">The net deducted.</param>
/// <param name="Vat">The VAT deducted.</param>
/// <param name="Gross">The gross deducted.</param>
/// <param name="AdvancePosition">The position of the line in the advance invoice, from 1.</param>
public sealed record DeductionRow(
    Guid LinkId,
    Guid AdvanceItemId,
    string AdvanceInvoiceNumber,
    DateOnly AdvanceInvoiceDate,
    [property: FixedScaleDecimal(2)] decimal VatRate,
    [property: FixedScaleDecimal(2)] decimal Net,
    [property: FixedScaleDecimal(2)] decimal Vat,
    [property: FixedScaleDecimal(2)] decimal Gross,
    int AdvancePosition);
